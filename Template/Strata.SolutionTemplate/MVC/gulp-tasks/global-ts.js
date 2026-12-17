module.exports = function (gulp, plugins, buildConfig) {
  return function () {
    const tsProject = plugins.typescript.createProject("assets/ts/tsconfig.json");

    const releaseBuild = "Release";

    return plugins.pump([
      gulp.src("assets/ts/global/**/*.ts"),
      tsProject(),
      plugins.concat("global.js"),
      plugins.if(buildConfig === releaseBuild, plugins.uglify()),
      plugins.if(buildConfig === releaseBuild, plugins.rename({ suffix: ".min" })),
      gulp.dest("wwwroot/js")
    ]);
  };
};
