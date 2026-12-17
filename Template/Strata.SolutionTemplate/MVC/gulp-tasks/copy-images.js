module.exports = function (gulp, plugins) {
  return function () {
    plugins.pump([
      gulp.src("assets/img/**/*"),
      gulp.dest("wwwroot/img")
    ]);
  };
};
