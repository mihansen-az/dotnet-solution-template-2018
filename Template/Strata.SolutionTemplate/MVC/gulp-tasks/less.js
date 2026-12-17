module.exports = function (gulp, plugins) {
  return function () {
    plugins.pump([
      gulp.src("assets/less/common/**/*.less"),
      plugins.concat("global.less"),
      plugins.less(),
      gulp.dest("wwwroot/css")
    ]);
  };
};
