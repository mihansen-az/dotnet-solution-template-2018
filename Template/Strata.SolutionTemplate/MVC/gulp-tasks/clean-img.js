module.exports = function (gulp, plugins) {
  return function () {
    return plugins.del([
      "wwwroot/img/**/*"
    ]);
  };
};
