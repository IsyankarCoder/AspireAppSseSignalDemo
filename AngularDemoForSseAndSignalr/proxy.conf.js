const target = process.env.services__apiservice__http__0 ||
  process.env.services__apiservice__https__0;

module.exports = {
  "/api": {
    target,
    secure: false,
    changeOrigin: true
  }
}
