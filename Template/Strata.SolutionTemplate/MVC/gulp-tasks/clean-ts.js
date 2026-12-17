module.exports = function (gulp, plugins) {
  return function () {
    return plugins.del([
      "assets/ts/**/*.js",
      "assets/ts/**/*.map"
    ]);
  };
};
