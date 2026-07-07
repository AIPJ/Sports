function loadCashfreeScript() {
  return new Promise((resolve, reject) => {
    if (window.Cashfree) {
      resolve(window.Cashfree);
      return;
    }
    const existing = document.querySelector('script[src*="cashfree.com/js"]');
    if (existing) {
      existing.addEventListener("load", () => resolve(window.Cashfree));
      existing.addEventListener("error", reject);
      return;
    }
    const script = document.createElement("script");
    script.src = "https://sdk.cashfree.com/js/v3/cashfree.js";
    script.async = true;
    script.onload = () => resolve(window.Cashfree);
    script.onerror = reject;
    document.head.appendChild(script);
  });
}

export async function openCashfreeCheckout({ paymentSessionId, mode = "sandbox" }) {
  const Cashfree = await loadCashfreeScript();
  const cashfree = Cashfree({ mode });
  return cashfree.checkout({
    paymentSessionId,
    redirectTarget: "_self",
  });
}
