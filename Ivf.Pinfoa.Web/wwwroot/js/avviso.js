window.pinfoaAvviso = {
    // Legge e cancella il cookie marcatore in un'unica operazione:
    // il popup automatico esce una volta sola per login.
    consumaFlagLogin: function () {
        try {
            const m = document.cookie.match(/(?:^|;\s*)PinfoaAvvisoPending=([^;]*)/);
            if (!m) {
                return false;
            }
            document.cookie = "PinfoaAvvisoPending=; Max-Age=0; path=/";
            return m[1] === "1";
        } catch (e) {
            return false;
        }
    }
};
