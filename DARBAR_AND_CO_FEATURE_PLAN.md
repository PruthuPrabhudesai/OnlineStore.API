# Darbar & Co - Product and Customer Feature Plan

## 1. Project Vision

Darbar & Co is a premium online marketplace for rare, antique, and high-value collectible items such as rugs, marble sculptures, carved furniture, paintings, silverware, and vintage decor. The experience should feel closer to a private gallery or concierge service than a typical low-cost e-commerce website.

The platform must help wealthy customers feel confident that:

- An item is genuine and accurately described.
- Every purchase is private, secure, and handled professionally.
- Delivery will protect a valuable or fragile item.
- They can obtain expert advice before and after purchase.
- A limited or unique item will not be misrepresented or sold twice.

## 2. Business Positioning

The website should communicate four business promises:

1. **Authenticity:** Show provenance, certificates, expert appraisals, and clear condition reports.
2. **Exclusivity:** Present rare and one-of-one pieces through private views and curated collections.
3. **Personal service:** Offer a concierge, appointment booking, product enquiries, and tailored recommendations.
4. **Trust:** Make payment, insurance, shipping, returns, and ownership history easy to understand.

The design should use premium imagery and restrained, elegant presentation. It should not use aggressive discount banners, countdown pressure, or excessive pop-ups.

## 3. Current Project Foundation

The repository already contains an ASP.NET Core API, Razor Pages UI, SQL Server support, ASP.NET Identity, JWT authentication, migrations, and basic product and authentication endpoints.

Current implementation examples:

- `StoreDbContext` for store data.
- `StoreAuthDbContext` for users and roles.
- JWT login and registration APIs.
- A basic product CRUD controller using an in-memory product list.
- Swagger and global exception/request logging middleware.

The next phase must replace demonstration data and placeholders with persistent domain models, customer-facing pages, and real order operations.

## 4. Customer Personas

### Collector

A repeat customer looking for a rare piece that matches an existing collection.

Needs:

- Detailed provenance and condition information.
- Comparisons with previously owned or viewed pieces.
- Private consultation and secure purchase options.
- Saved searches and wishlist items.

### Interior Designer or Architect

A professional purchasing items for a client or project.

Needs:

- High-resolution images and exact dimensions.
- Materials, finish, origin, weight, lead time, and room-scale views.
- Multiple-item quotations and trade accounts.
- Project or client reference support.

### Wealthy Gift Buyer

A customer purchasing an expensive or unique gift.

Needs:

- Simple, discreet checkout.
- Gift wrapping and personalized messaging.
- White-glove delivery.
- Confidential records and invoice options.

### First-Time Luxury Buyer

A customer unfamiliar with antique terminology or valuation.

Needs:

- Clear explanation of authenticity and condition.
- Expert guidance.
- Transparent pricing and purchase protection.
- Assistance with a first visit or purchase.

## 5. Core Customer Features

### 5.1 Luxurious, Responsive Homepage

- Rotating featured collection instead of a generic sales carousel.
- Curated category entry points such as rugs, marble, furniture, sculpture, art, and decor.
- New acquisitions and recently sold pieces.
- Search, category, country, period, material, and price filtering.
- Editorial sections explaining the story behind collections and artisans.
- A clear private-consultation call to action.

### 5.2 Advanced Product Discovery

- Full-text search with spelling tolerance and keyword suggestions.
- Filters for category, period, origin, material, condition, dimensions, color, and price range.
- Sort by featured, newest, rarity, price, or recently reduced items.
- Wishlist and saved searches.
- Recently viewed items stored privately for signed-in users.
- Collection pages for exhibitions, designers, regions, and time periods.

### 5.3 Premium Product Detail Page

Every product detail page should include:

- Gallery of professional wide, close-up, side, back, damage, scale, and room-context images.
- Optional 360-degree or short video preview.
- Name, unique reference number, price, and availability.
- Exact dimensions including height, width, depth, and weight.
- Origin, maker or workshop, period or era, materials, and techniques.
- Detailed condition report with known restoration or repair notes.
- Provenance and ownership history where appropriate and legally shareable.
- Certificate and authenticity documents.
- Estimated rarity and purchase or resale information only where verified.
- Shipping size, insurance, packing, and delivery estimate.
- Related pieces and stylistic recommendations.
- Button to enquire, request a private viewing, reserve, or buy.

A product should never disappear from the customer's view after purchase; instead, mark it as sold and preserve its catalogue page for trust and provenance.

### 5.4 Authenticity and Provenance

- Unique item record and inventory reference.
- Certificate of authenticity and appraisal attachments.
- Expert verification status.
- Seller or source identity shown when appropriate.
- Audit history for important changes.
- QR code or public verification page for a purchased item, if enabled.

### 5.5 Account and Profile

- Registration and login using email or phone.
- Email or SMS verification.
- Password reset and optional multi-factor authentication.
- Customer profile, shipping addresses, and billing preferences.
- Wishlist and saved searches.
- Saved private-view appointment history.
- Purchase and enquiry history.
- Certificates, invoices, shipping documents, and care instructions.

User-facing roles should include at least Customer, VIP Customer, Concierge, Sales, Inventory Manager, and Admin. Access must follow least-privilege rules.

### 5.6 Wishlist and Saved Items

- Add and remove saved pieces.
- Notify customers when an item becomes available, price changes, or a similar piece is acquired.
- Optional private collections for customers and designers.
- Share a curated collection privately with a token or invitation.

### 5.7 Enquiry and Concierge

- General WhatsApp, phone, email, and website chat links.
- Structured enquiry with optional preferred contact method and time.
- Reserve or hold a piece without payment for a configured time.
- Request an additional image, material sample, appraisal, or video call.
- Request a private showroom or virtual viewing.
- Assign enquiries to a concierge or sales representative.
- Conversation history and follow-up status.

A large purchase should allow direct contact without forcing payment immediately.

### 5.8 Buying and Checkout

The first release may support secure card and bank-transfer purchases. Later releases may support escrow or trade financing.

Required behavior:

- Clear item availability and price validation before checkout.
- Currency selection and conversion disclosure.
- Taxes, duties, insurance, and delivery estimate shown separately.
- Support for partial or staged payment only when explicitly approved.
- Secure payment gateway integration.
- Fraud and duplicate-order checks.
- Reservation released after payment timeout.
- Clear terms for cancellations and returns.
- Confirmation by email and customer account.
- Invoice and payment receipt generation.

Checkout must never mislead the customer about an antique's return eligibility, condition, or customs duties.

### 5.9 Shipping and Delivery

- Address validation and remote-area cost checks.
- White-glove delivery for high-value furniture and sculpture.
- Crating, packing, temperature or handling requirements, and insurance.
- Door delivery, room placement, unpacking, and installation options.
- Shipping cost calculated from weight and dimensions.
- Tracking and delivery appointment scheduling.
- Photo and signature confirmation.
- International customs, duties, export permits, and import restrictions.
- Return shipping procedure for eligible items.

### 5.10 Post-Purchase Customer Service

- Care and restoration guidance.
- Certificate and purchase document downloads.
- Installation or specialist-contact support.
- Warranty or guarantee information where applicable.
- Returns and damage claims.
- Resale or consignment enquiry for a future transaction.
- Optional valuation reminder or collection appraisal.

## 6. Trust and Legal Features

- Public authenticity and return policies.
- Product condition terminology explained to customers.
- Required legal information and business identity.
- Terms for reserve, cancellation, deposits, and refunds.
- Clear tax, invoice, customs, and duty disclosures.
- Privacy notice and consent management.
- Cookie consent where required.
- Account and data deletion request.
- Accessibility in accordance with applicable standards.
- Copyright notice for images and descriptions.

## 7. Administrative Features

### 7.1 Inventory Management

- Add, edit, archive, reserve, and mark items as sold.
- Unique SKU/reference and serial number support.
- Category, collection, material, origin, period, and custom attributes.
- Dimensions and weight used for shipping calculations.
- Multiple images and document attachments.
- Draft and published states.
- Inventory-level status: draft, available, on hold, sold, consigned, or withdrawn.
- Full change history.
- Duplicate or missing mandatory-data validation.

### 7.2 Authenticity and Documentation

- Store certificates and appraisals securely.
- Record expert names and verification dates.
- Manage provenance details.
- Track document expiry or revalidation when relevant.
- Control whether sensitive records are shown publicly.

### 7.3 Order and Sales Operations

- Order dashboard and status workflow.
- Reservation and deposit management.
- Customer and item history.
- Payment reconciliation and refund processing.
- Shipping assignment and tracking updates.
- Fraud review queue.
- Exportable sales, tax, and inventory reports.

### 7.4 CRM and Concierge

- Unified customer timeline.
- Lead, enquiry, and appointment management.
- Assigned staff and follow-up reminders.
- Customer tags and private purchase preferences.
- Communication history.
- Quote creation for one or multiple items.
- Internal notes that are never exposed to customers.

### 7.5 Content and Catalogue Management

- Homepage editorial sections.
- Curated collections and campaigns.
- Collection stories and category explanations.
- Product text, image crops, featured placement, and search metadata.
- Preview unpublished pages.
- Scheduled publishing.

### 7.6 Business Reporting

- Sales by category, origin, period, and sales representative.
- Conversion from enquiry to sale.
- Average sale value and repeat-customer rate.
- Inventory age and unsold-item reports.
- Wishlist and saved-search demand signals.
- Appointment and concierge response metrics.
- Shipping damage and return reports.

## 8. Recommended Domain Data

The store database should be designed around the following areas:

- User profile and addresses.
- Product or collectible item.
- Category and curated collection.
- Images and documents.
- Provenance and authenticity record.
- Inventory status and reservation.
- Cart and quote.
- Order and order line.
- Payment transaction.
- Shipping shipment and tracking event.
- Enquiry and conversation.
- Appointment.
- Wishlist and saved search.
- Product review or expert note.
- Staff assignment and audit history.

One item should have one authoritative inventory record and should not be represented independently in multiple carts or orders.

## 9. API Areas

Suggested REST API sections:

- `Auth`: registration, login, token refresh, password recovery, account verification.
- `Users`: profile, addresses, preferences, roles.
- `Categories`: public hierarchy and catalogue filters.
- `Products`: catalogue, detail, search, filters, and images.
- `Collections`: curated collections and story content.
- `Wishlist`: customer saved items and alerts.
- `Search`: search suggestions and saved searches.
- `Cart`: add, update, reserve, and remove items.
- `Orders`: creation, status, invoice, and payment.
- `Payments`: payment initiation and gateway callback.
- `Shipments`: quotation, booking, tracking, and delivery.
- `Enquiries`: sales and concierge enquiries.
- `Appointments`: showroom and virtual consultation scheduling.
- `Documents`: authenticated upload and download.
- `Admin`: inventory, CRM, content, reports, and audit logs.

Sensitive operations require authorization and server-side validation. A client must never be trusted to set price, availability, discount, or inventory status.

## 10. Recommended Technical Improvements

### High Priority

- Replace in-memory product storage with persistent entities and EF Core repositories.
- Add `DbSet` properties and migrations for every production domain entity.
- Secure every admin endpoint with roles and authorization policies.
- Prevent unauthenticated role escalation during registration.
- Add refresh tokens and robust token expiry handling.
- Add validation for all API input and consistent response DTOs.
- Store secrets in environment variables or a secret manager, not source control.
- Add image validation and secure cloud or server storage.
- Add integration and unit tests for pricing, inventory, payment, and authorization rules.
- Add OpenAPI documentation and standardized error responses.

### Medium Priority

- Add Redis or in-memory caching for catalogues and search facets.
- Add background jobs for payment reconciliation, stock reservation expiry, and notifications.
- Add an email/SMS provider.
- Add search indexing for a larger catalogue.
- Add structured logging and health checks.
- Add rate limiting and account lockout protection.
- Add malware scanning and file-type checks for uploads.

## 11. Implementation Phases

### Phase 1 - Catalogue Foundation

**Goal:** Replace demo data and create a trustworthy public catalogue.

- Product, category, image, and document entities.
- Database migrations and seed data.
- Product CRUD for authorized staff.
- Public catalogue and detail pages.
- Search and basic filtering.
- Authentication and role protection.

**Completion criteria:** Staff can publish a complete collectible, and customers can view it without API or demo placeholders.

### Phase 2 - Customer Accounts and Interest

**Goal:** Let customers establish a relationship with the brand.

- Complete profile and addresses.
- Wishlist and saved searches.
- Enquiry and concierge form.
- Email notifications.
- Private appointments.
- Sold item and availability states.

**Completion criteria:** A visitor can save an item, enquire with an item attached, and receive a confirmation.

### Phase 3 - Secure Purchase

**Goal:** Support real and audited transactions.

- Cart or reservation flow.
- Server-side price and stock validation.
- Payment gateway integration.
- Deposit support if required by the business.
- Orders, invoices, and receipts.
- Shipment and tracking data.

**Completion criteria:** A payment cannot complete for an unavailable item and every successful payment produces an immutable order record.

### Phase 4 - Luxury Operations

**Goal:** Operate the business, not only the website.

- Admin inventory dashboard.
- CRM and enquiry assignment.
- Provenance and certificate workflow.
- White-glove delivery records.
- Reports and staff audit logs.
- Content and collection management.

**Completion criteria:** Staff can process inventory, sales, enquiries, shipment, and post-purchase service from one system.

### Phase 5 - Differentiation and Scale

**Goal:** Improve exclusivity and customer retention.

- Virtual showroom or 360-degree views.
- Private client portals.
- Trade-account ordering.
- Personalized acquisition alerts.
- AI-assisted product discovery, only with human and data-privacy controls.
- Consignment and resale services.
- Multi-language and currency support.

**Completion criteria:** Measurable improvement in repeat visits, enquiry conversion, and high-value sales.

## 12. Product Backlog Priorities

| Priority | Feature | Customer or Business Reason |
|---|---|---|
| P0 | Real product database and inventory status | Prevent demo data and accidental sale of unavailable items |
| P0 | Authenticity, provenance, and condition fields | Essential for customer trust |
| P0 | Secure staff and customer accounts | Prevent unauthorized access or role misuse |
| P0 | Product detail and image gallery | Customers must assess valuable items visually |
| P0 | Enquiry and concierge service | Expensive items often need expert conversation |
| P1 | Search and filtering | Helps customers find rare items quickly |
| P1 | Wishlist and saved searches | Supports high-involvement, repeat purchase journeys |
| P1 | Reservation and order flow | Converts serious intent into revenue |
| P1 | Payment, invoice, and receipt | Essential for commercial operation |
| P1 | White-glove shipping and tracking | Protects valuable objects and trust |
| P1 | Admin CRM and inventory dashboard | Enables staff to operate the business |
| P2 | Private collections and virtual viewings | Creates premium exclusivity |
| P2 | Content and editorial collections | Builds brand story and organic discovery |
| P2 | Trade and designer accounts | Creates a valuable professional customer segment |
| P2 | Customer post-purchase portal | Improves service and repeat business |
| P3 | Resale, valuation, and consignment | Long-term loyalty and additional revenue |

## 13. Acceptance Rules for Core Data

A published product must have:

- A unique reference number.
- Name and description.
- At least one high-quality image.
- Category and inventory status.
- Price or an explicitly managed enquiry-only state.
- Dimensions or a documented reason for omission.
- Origin or period information or a visible "to be verified" rule.
- Condition report.
- Shipping method or serviceability status.

A sold item must:

- Have a final immutable sale record.
- No longer be available for cart or reservation.
- Display as sold while preserving catalogue history.
- Prevent price or inventory changes that alter historical orders.

An enquiry must:

- Be linked to a customer or provide a valid contact method.
- Display the relevant item where applicable.
- Be assigned and tracked by staff.
- Include consent and privacy information.

## 14. Non-Functional Requirements

- **Security:** JWT validation, Identity, HTTPS, authorization policies, secret management, secure file storage, audit logs, and account protection.
- **Reliability:** Payment, inventory, and reservation operations must avoid double-sale and partial database updates.
- **Performance:** Search and catalogue pages should remain responsive with image optimization and pagination.
- **Availability:** Critical customer pages and admin operations should have health checks and monitoring.
- **Privacy:** Only collect necessary personal data and restrict provenance or internal records.
- **Accessibility:** Keyboard navigation, readable contrast, alternative text, captions, and accessible forms.
- **Localization:** Prepare the database and UI for future currency, unit, language, and region changes.
- **Maintainability:** Use repositories or application services where appropriate and keep controllers thin.

## 15. Quality and Testing Priorities

Test the following business-critical behavior:

- One item cannot be sold or held twice.
- A reservation expires correctly.
- A changed or removed item cannot be purchased at an outdated price.
- Unverified staff cannot create or publish inventory.
- Customers cannot access other customers' orders or documents.
- Payment confirmation and refund states remain consistent.
- Shipping and tax estimates use dimensions and destination correctly.
- Authentication, role assignment, password reset, and token expiry behave safely.
- Product documents are available only to authorized users.
- Sold items cannot be accidentally relisted without a new inventory action.

## 16. Success Metrics

After the MVP, measure:

- Catalogue-to-enquiry conversion.
- Enquiry-to-sale conversion.
- Concierge response time.
- Private-view booking rate.
- Add-to-wishlist and saved-search usage.
- Repeat customer percentage.
- Average transaction value.
- Cart or reservation abandonment.
- Shipping damage and dispute rate.
- Inventory age.
- Percentage of products with complete authenticity and condition records.

## 17. Final Scope Recommendation

The capstone team should not begin with every luxury feature. The recommended minimum viable product is:

1. Secure accounts and roles.
2. Persistent high-quality product catalogue.
3. Search and filtering.
4. Detailed product pages with authenticity and condition information.
5. Wishlist and customer enquiries.
6. Reservation or simple order flow.
7. Payment confirmation and invoice.
8. Admin inventory and order tools.
9. White-glove shipping fields and tracking.
10. Operational reporting and audit history.

This sequence creates a credible premium marketplace while keeping the implementation focused and achievable for the team.
