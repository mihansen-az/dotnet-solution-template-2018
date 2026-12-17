module.exports = function (gulp, plugins) {
  return function () {
    plugins.pump([
      gulp.src("favicon.ico"),
      gulp.dest("wwwroot")
    ]);
  };
};
