/// <binding AfterBuild='default' Clean='clean' ProjectOpened='watch' />
/// <reference path="node_modules/requirejs/require.js" />
"use strict";

var fs          = require("fs");
var gulp        = require("gulp");
var plugins     = require("gulp-load-plugins")({ pattern: ["gulp-*", "gulp.*", "@*/gulp{-,.}*", "del", "pump"] });
var runSequence = require("run-sequence");

var buildConfig = JSON.parse(fs.readFileSync("gulp-config.json", "utf8")).buildConfig;

function getTask(task) { return require(`./gulp-tasks/${task}`)(gulp, plugins, buildConfig); }

gulp.task("build-css",     function (callback) { runSequence(["clean-css", "clean-less"], ["copy-css", "less"],                callback); });
gulp.task("build-scripts", function (callback) { runSequence("clean", ["build-css", "copy-images", "typescript"],              callback); });
gulp.task("clean",         function (callback) { runSequence(["clean-css", "clean-img", "clean-js", "clean-less", "clean-ts"], callback); });
gulp.task("default",       function (callback) { runSequence("clean", ["build-scripts", "copy-favicon"],                       callback); });
gulp.task("typescript",    function (callback) { runSequence(["copy-scripts", "global-ts", "other-ts"],                        callback); });

gulp.task("clean-css",    getTask("clean-css"));
gulp.task("clean-img",    getTask("clean-img"));
gulp.task("clean-js",     getTask("clean-js"));
gulp.task("clean-less",   getTask("clean-less"));
gulp.task("clean-ts",     getTask("clean-ts"));
gulp.task("copy-css",     getTask("copy-css"));
gulp.task("copy-favicon", getTask("copy-favicon"));
gulp.task("copy-images",  getTask("copy-images"));
gulp.task("copy-scripts", getTask("copy-scripts"));
gulp.task("global-ts",    getTask("global-ts"));
gulp.task("less",         getTask("less"));
gulp.task("other-ts",     getTask("other-ts"));

gulp.task("watch", function () {
  gulp.watch("assets/img/**/*.css", ["copy-images"]);
  gulp.watch("assets/less/**/*.less", ["less"]);
  gulp.watch("assets/ts/**/*.ts", ["typescript"]);
});
