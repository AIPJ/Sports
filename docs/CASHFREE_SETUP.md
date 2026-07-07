# Cashfree Payment Gateway Setup

PlayDistrict uses **Cashfree Payments** for slot bookings (UPI, debit/credit cards, net banking).

## 1. Cashfree merchant account

1. Sign up at [cashfree.com](https://www.cashfree.com/)
2. Complete KYC and activate your merchant account
3. In **Developers → API Keys**, copy:
   - **App ID** (Client ID)
   - **Secret Key** (Client Secret)

## 2. Backend configuration

Add to `appsettings.Development.json` or environment variables:

```json
{
  "Cashfree": {
    "ClientId": "YOUR_APP_ID",
    "ClientSecret": "YOUR_SECRET_KEY",
    "Environment": "sandbox",
    "ApiVersion": "2023-08-01",
    "ReturnUrlBase": "http://localhost:3000"
  },
  "Payments": {
    "Provider": "Cashfree"
  }
}
```

| Setting | Description |
|---------|-------------|
| `Environment` | `sandbox` for testing, `production` for live |
| `ReturnUrlBase` | Frontend URL after payment (must be whitelisted in Cashfree dashboard) |

**Without credentials:** the API runs in **mock mode** — orders auto-complete as PAID for local dev.

## 3. Whitelist your domain

In Cashfree Merchant Dashboard → **Developers → Whitelisting**, add:

- `http://localhost:3000` (development)
- Your production domain (e.g. `https://app.playdistrict.in`)

## 4. Webhook (optional, recommended for production)

Configure webhook URL in Cashfree dashboard:

```
https://your-api-domain/api/v1/payments/cashfree/webhook
```

Events: `PAYMENT_SUCCESS_WEBHOOK`, order status `PAID`

## 5. Customer payment flow

1. Player browses **Games** → **Published event slots**
2. Clicks **Book & pay** → `/batches/{batchId}/book`
3. Backend creates a pending booking + Cashfree order
4. Cashfree hosted checkout opens (UPI / cards)
5. After payment, user returns to `/payment/return?order_id=...`
6. Backend confirms order status → booking **Confirmed**

## 6. API endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/v1/bookings/batch/{batchId}` | Reserve slot (pending) |
| POST | `/api/v1/payments/create-order` | Create Cashfree order |
| POST | `/api/v1/payments/confirm-cashfree` | Verify payment after redirect |
| POST | `/api/v1/payments/cashfree/webhook` | Cashfree server webhook |
| GET | `/api/v1/events/published` | List bookable events |
| GET | `/api/v1/events/batches/{batchId}` | Slot details for checkout |

## 7. Sandbox test cards / UPI

Use Cashfree sandbox dashboard test credentials:
- [Cashfree test data](https://www.cashfree.com/docs/payments/online/resources/sandbox)

## 8. Switching back to Razorpay

Set `Payments:Provider` to `Razorpay` and configure `Razorpay:KeyId` / `KeySecret`.
