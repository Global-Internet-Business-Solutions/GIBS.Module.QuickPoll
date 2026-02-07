/* Module   Script */
var GIBS = GIBS || {};

GIBS.QuickPoll = {
    getFingerprint: function () {
        // Simple canvas/navigator fingerprinting
        var str = navigator.userAgent + navigator.language + screen.colorDepth + screen.width + screen.height + new Date().getTimezoneOffset();
        var hash = 0;
        for (var i = 0; i < str.length; i++) {
            var char = str.charCodeAt(i);
            hash = ((hash << 5) - hash) + char;
            hash = hash & hash;
        }
        return hash.toString();
    }
};