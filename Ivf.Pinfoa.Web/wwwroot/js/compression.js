window.compressString = function (input) {
    return LZString.compressToUTF16(input);
};
window.decompressString = function (input) {
    return LZString.decompressFromUTF16(input);
};