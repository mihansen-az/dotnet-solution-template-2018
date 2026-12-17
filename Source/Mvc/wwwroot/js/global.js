function capitalize(input, preLower) {
    if (preLower === undefined) {
        preLower = true;
    }
    if (preLower) {
        input = input.toLowerCase().replace(/\b[a-z]/g, function (letter) { return letter.toUpperCase(); });
    }
    else {
        input = input.replace(/\b[a-z]/g, function (letter) { return letter.toUpperCase(); });
    }
    return input;
}

Number.isInteger = Number.isInteger || (function (value) { return typeof value === "number" && isFinite(value) && Math.floor(value) === value; });

(function (factory) {
    if (typeof module === "object" && typeof module.exports === "object") {
        var v = factory(require, exports);
        if (v !== undefined) module.exports = v;
    }
    else if (typeof define === "function" && define.amd) {
        define(["require", "exports", "moment"], factory);
    }
})(function (require, exports) {
    "use strict";
    Object.defineProperty(exports, "__esModule", { value: true });
    var moment = require("moment");
    function setLastUpdatedTime() {
        var formattedTime = moment().format("MM/DD/YYYY HH:mm");
        document.getElementById("LastUpdatedSpan").innerHTML = "Last Updated: " + formattedTime;
    }
});
