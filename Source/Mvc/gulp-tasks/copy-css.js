module.exports = function (gulp, plugins, buildConfig) {
  const thirdPartyDebugCss = [
    "node_modules/bootstrap/dist/css/bootstrap.css",
    "node_modules/font-awesome/css/font-awesome.css"
  ];

  const thirdPartyReleaseCss = [
    "node_modules/bootstrap/dist/css/bootstrap.min.css",
    "node_modules/font-awesome/css/font-awesome.min.css"
  ];

  const debugBuild = "Debug";
  const releaseBuild = "Release";

  return function () {
    if (buildConfig === debugBuild) {
      plugins.pump([
        gulp.src(thirdPartyDebugCss),
        gulp.dest("wwwroot/css")
      ]);
    }

    if (buildConfig === releaseBuild) {
      plugins.pump([
        gulp.src(thirdPartyReleaseCss),
        plugins.csso(),
        gulp.dest("wwwroot/css")
      ]);
    }
  };
};
