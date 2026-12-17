module.exports = function (gulp, plugins, buildConfig) {
  return function () {
    const thirdPartyDebugJs = [
      "node_modules/bootstrap/dist/js/bootstrap.js",
      "node_modules/jquery/dist/jquery.js",
      "node_modules/moment/moment.js",
      "node_modules/popper.js/dist/umd/popper.js",
      "node_modules/requirejs/require.js"
    ];

    const thirdPartyReleaseJs = [
      "node_modules/bootstrap/dist/js/bootstrap.min.js",
      "node_modules/jquery/dist/jquery.min.js",
      "node_modules/moment/min/moment.min.js",
      "node_modules/popper.js/dist/umd/popper.min.js",
      "node_modules/requirejs/require.js"
    ];

    const debugBuild = "Debug";

    return plugins.pump([
      gulp.src((buildConfig === debugBuild) ? thirdPartyDebugJs : thirdPartyReleaseJs),
      gulp.dest("wwwroot/js")
    ]);
  };
};
