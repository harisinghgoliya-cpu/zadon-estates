# Zadon Estates — Business & Technical Requirements

Dec 1, 2026 · @HariSingh

## 1. Executive summary

Build a verified, Hindi-first property marketplace for plots, flats, houses and agricultural land, launching in Sikar and designed from day one to scale across Rajasthan and then Tier-2/3 India. **Brand name: Zadon Estates (a Zadon Technology product)**.

**The problem in Sikar today:** property deals run on WhatsApp forwards, local dealers and word of mouth. Prices are opaque, titles are often unclear (old panchayat pattas, unconverted agricultural land, disputed khasras), and national portals (99acres, MagicBricks, Housing.com) have thin, unverified inventory in small cities.

**Our wedge — trust, not just listings:**

- Every listing gets a *Verified* level: owner KYC, document check (patta / registry / jamabandi), physical visit, geo-tagged photos.

- Local data no national portal shows well: DLC rate per zone, land-use (90A conversion) status, patta type, distance to schools, coaching hubs and highways.

- Hindi + English, voice search, WhatsApp-native sharing — built for how Sikar actually buys.

- Agents, builders, banks, lawyers and surveyors on one platform, so the deal closes inside the app.

**Scale path:** Sikar (6–9 months) → Shekhawati belt: Jhunjhunu, Churu, Nagaur (year 1) → all Rajasthan district HQs (year 2) → Tier-2/3 cities in other states (year 3+). Architecture is multi-city, multi-language and multi-state from the first release so expansion is configuration, not rework.

**North-star metric:** verified deals closed through the platform per month (not listing count).

## 2. Business requirements

### 2.1 User types (personas)

| User                                                                         | What they need                                                  | How they pay us                                   |
|------------------------------------------------------------------------------|-----------------------------------------------------------------|---------------------------------------------------|
| Buyer / investor (local + NRI / outside-Sikar families of coaching students) | Verified listings, real prices, title clarity, site visit, loan | Free; paid add-ons (legal check, verified report) |
| Individual owner / seller                                                    | Reach serious buyers fast without a broker                      | Free basic listing; paid boost / premium          |
| Agent / dealer (RERA-registered)                                             | Leads, CRM, listing tools, digital visiting card                | Monthly subscription + lead packs                 |
| Builder / colonizer                                                          | Project pages, lead funnel, inventory & booking                 | Project listing fee, featured slots, CPL          |
| Tenant / landlord (phase 2)                                                  | Rentals, PG/hostel near coaching hubs                           | Subscription / listing fee                        |
| Partners: banks/NBFCs, lawyers, surveyors, valuers, packers, interior        | Qualified customers                                             | Referral commission / listing fee                 |
| Internal: admin, verifier (field staff), support, sales                      | Back-office tools                                               | —                                                 |

### 2.2 Property categories

- **Plots:** residential, commercial, JDA/UIT/Nagar Parishad approved, colony plots, 90A-converted land, farmhouse plots.

- **Flats / houses:** apartments, independent houses, villas, builder floors; new launch, under-construction, ready, resale.

- **Land:** agricultural (khasra-based, in bigha/acre), industrial (RIICO), commercial land, land for joint development.

- **Commercial (phase 2):** shops, showrooms, godowns, offices, hostels/PG buildings.

- **Units:** support local units — bigha, biswa, gaj (sq yd), sq ft, sq m, acre — with automatic conversion. Sikar buyers think in *gaj* and *bigha*.

### 2.3 Revenue model

1.  **Agent subscriptions** (₹999–₹4,999/month tiers): listing quota, CRM, verified badge, lead priority.

2.  **Builder packages:** project microsite, featured placement, campaign management, per-lead pricing.

3.  **Owner premium listings:** boost, top-of-search, photo/video shoot, "Verified by us" badge (₹499–₹2,999 one-time).

4.  **Transaction services:** legal title check, document drafting, registry assistance, patta/mutation help — fixed fee per service.

5.  **Home-loan referrals:** commission from banks/NBFCs on disbursal.

6.  **Ads:** banners for banks, cement/steel, interiors, solar.

7.  **Data products (year 2+):** price index and area reports for banks, builders, investors.

8.  **Assisted brokerage (optional, later):** own RERA-registered agent desk for high-value deals.

Prices above are placeholders to validate with 20–30 Sikar dealers before launch.

### 2.4 Legal and compliance requirements

- **Company setup:** Pvt Ltd, GST registration, trademark for brand + logo, domain and app-store accounts in company name.

- **RERA Rajasthan:** registered projects must show RERA number and the RERA website on every ad; agents facilitating sales must be RERA-registered. The app must capture and display RERA project/agent numbers and the QR code, and block promotion of unregistered projects that need registration. Raj-RERA has moved to make QR codes mandatory in advertisements (July 2026) — confirm exact rules with a lawyer before launch.

- **Decide our role:** pure listing platform (intermediary) vs. RERA-registered agent. Start as platform; register as agent before doing assisted brokerage.

- **IT Act intermediary rules:** grievance officer, terms of use, takedown process, fake-listing policy.

- **DPDP Act 2023 + Rules:** consent for personal data, privacy notice in Hindi + English, data-deletion request flow, breach reporting, store data in India.

- **KYC:** Aadhaar via DigiLocker/offline e-KYC (never store full Aadhaar number), PAN for agents/builders.

- **Payments:** RBI-compliant gateway (Razorpay/Cashfree); never hold buyer–seller token money in our account in phase 1.

- **Disclaimers:** DLC rates, land-record data and price estimates are informational, not legal advice.

### 2.5 Local data the product must understand

- **Title documents:** registry (sale deed), patta (Nagar Parishad / UIT / Gram Panchayat), jamabandi nakal, 90A conversion order, approved layout plan, NOC, mutation (namantaran).

- **Apna Khata (e-Dharti):** jamabandi, khasra and Bhu Naksha lookup for land listings.

- **e-Panjiyan (IGRS Rajasthan):** DLC rate per zone, stamp duty and registration fee calculator.

- **Raj-RERA portal:** project and agent registration lookup.

- **Sikar geography:** wards, colonies, Piprali Road / Nawalgarh Road / Jaipur Road / Fatehpur Road corridors, coaching belts, villages within 25 km.

### 2.6 Go-to-market (Sikar)

1.  **Supply first (months 1–2):** onboard 100+ dealers and 10+ colonizers; field team digitises 2,000+ listings with photos and documents.

2.  **Trust launch:** "Verified" badge campaign; free title check for the first 500 listings.

3.  **Demand:** local newspapers (Patrika, Bhaskar Sikar edition), hoardings on Piprali Road, Instagram/YouTube reels with local creators, WhatsApp groups, parents of coaching students.

4.  **Offline presence:** a small office + partner kiosks at banks and registry office.

5.  **Retention:** price alerts, area price trends, saved searches, "new plots in your colony" notifications.

### 2.7 Competition

| Player                                       | Strength                        | Gap we exploit in Sikar                                                    |
|----------------------------------------------|---------------------------------|----------------------------------------------------------------------------|
| 99acres, MagicBricks, Housing.com            | Brand, metro inventory          | Thin, unverified small-city inventory; English-first; no patta/DLC context |
| NoBroker                                     | No-brokerage model              | Rentals/metros focus; weak in Rajasthan Tier-3                             |
| Facebook Marketplace / OLX / WhatsApp groups | Free, high reach                | Zero verification, spam, fraud                                             |
| Local dealers                                | Relationships, ground knowledge | No tech — we make them our customers, not competitors                      |

### 2.8 Business KPIs

- Verified active listings per city; % listings with documents verified.

- Leads per listing; lead-to-site-visit and site-visit-to-deal conversion.

- Paying agents/builders, MRR, churn, ARPU.

- Buyer MAU, D30 retention, app rating (target 4.5+).

- Fraud reports per 1,000 listings; time to resolve a complaint.

## 3. Functional requirements

Four apps share one backend: **Buyer/Seller app** (Android, iOS, web), **Partner app** (agents and builders), **Field Verifier app**, and **Admin web panel**. Priority: P0 = MVP launch, P1 = within 3 months of launch, P2 = scale phase.

### 3.1 Onboarding and accounts

- P0: Phone OTP login, Google/Apple sign-in; language choice (Hindi/English) on first screen.

- P0: Role selection — buyer, owner, agent, builder; one account can hold multiple roles.

- P0: Profile, saved city/area, notification preferences, consent screen (DPDP).

- P1: KYC via DigiLocker (Aadhaar masked) and PAN; RERA number capture and verification for agents/builders.

- P1: Business profile for agents: logo, office address, team members, service areas.

- P2: Account deletion and data export self-service.

### 3.2 Listing (post property)

- P0: Step-by-step wizard: type → location (map pin + colony/ward) → size (gaj/bigha/sq ft with conversion) → price (total + per gaj) → photos/video → documents → contact preference.

- P0: Category-specific fields — plot: facing, road width, corner, boundary wall, approval authority, patta type; flat: BHK, floor, furnishing, age, parking; land: khasra no., bigha, irrigation, road access, land use (agricultural / 90A converted).

- P0: Upload up to 20 photos + 2 videos; auto-compress, watermark, blur faces/number plates.

- P0: Draft save, edit, mark sold, renew; listing expires after 60 days unless renewed (keeps data fresh).

- P1: Voice-to-listing in Hindi ("mera 200 gaj ka plot Piprali Road pe hai" → filled form) using speech-to-text + AI extraction.

- P1: Duplicate detection (same plot posted by multiple agents) via image hash + geo + size match.

- P1: Bulk upload (Excel/CSV) for agents and builders.

- P2: 360° photos, drone video, virtual tour.

### 3.3 Search and discovery

- P0: Search by area/colony/landmark with Hindi + English + Hinglish spelling tolerance ("Piprali", "पिपराली", "piparali").

- P0: Filters: type, budget, size, facing, approval, verified only, posted by (owner/agent/builder), RERA registered, ready/under construction.

- P0: Map view with clustered pins; draw-on-map search; list/map toggle.

- P0: Sort by newest, price, price per gaj, distance, verified.

- P1: Saved searches with instant alerts (push + WhatsApp).

- P1: Nearby: schools, coaching institutes, hospitals, bus stand, railway station, highway, upcoming projects.

- P1: Voice search in Hindi.

- P2: AI recommendations ("similar plots", "you may like") and natural-language search ("Jaipur road pe 30 lakh tak east facing plot").

### 3.4 Property detail page

- P0: Gallery, price, price per gaj, key specs, description, map location, posted by, posted date, views count.

- P0: Trust panel: verification level, documents checked, last verified date, RERA number + QR.

- P0: Contact actions: call (masked number), WhatsApp, chat, request site visit.

- P1: DLC rate for that zone + stamp duty & registration fee estimate.

- P1: Area price trend (median price per gaj, last 12 months).

- P1: EMI calculator and "check loan eligibility".

- P1: Report listing (fake, sold, wrong price, fraud).

### 3.5 Verification and trust (the core moat)

| Level               | What is checked                                                                  | Who               |
|---------------------|----------------------------------------------------------------------------------|-------------------|
| Basic               | Phone OTP, no spam pattern                                                       | System            |
| ID verified         | Owner/agent KYC, RERA number valid                                               | System + ops      |
| Documents verified  | Registry/patta/jamabandi matched to owner name and plot details; layout approval | Legal ops team    |
| Site verified       | Field visit, geo-tagged timestamped photos, boundary and road check              | Field verifier    |
| Title report (paid) | Ownership chain, encumbrance, pending mutation, litigation search                | Empanelled lawyer |

- P0: Verification workflow with states, SLA timers, rejection reasons, re-submission.

- P1: Fraud engine: price far below area median, same phone across many cities, stolen photos (reverse image match), rapid listing bursts.

- P1: Ratings and reviews for agents and builders (only after a verified interaction).

### 3.6 Leads, chat and site visits

- P0: In-app chat (text, photos, documents, location) with read receipts; masked phone calling via cloud telephony.

- P0: Lead inbox for sellers/agents with status: new → contacted → site visit → negotiation → won/lost.

- P1: Site-visit booking with calendar slots, reminders, check-in at site, feedback.

- P1: Offer / negotiation flow: buyer submits offer, seller accepts/counters.

- P2: Video call tours.

### 3.7 Partner CRM (agents and builders)

- P0: Dashboard: listings, views, leads, conversion.

- P1: Lead management, follow-up reminders, notes, tags, team assignment.

- P1: Digital visiting card and shareable listing catalogue (one link, WhatsApp-ready).

- P1: Subscription and invoice management (GST invoices).

- P2: Builder inventory management: tower/plot layout map with available/booked/sold, booking amount collection, payment schedules, customer portal.

### 3.8 Transaction services (deal closure)

- P1: Request legal title check, agreement drafting (agreement to sell, rent agreement), registry slot assistance.

- P1: Home-loan application to partner banks with document upload and status tracking.

- P2: Patta / mutation / 90A conversion assistance as a paid service.

- P2: Escrow-style token payment via a licensed partner (only after legal review).

- P2: Post-deal: packers, interiors, solar, property tax reminders.

### 3.9 Notifications

- Push, SMS, WhatsApp (Business API), email; user controls per channel.

- Triggers: new matching listing, price drop, lead received, chat message, site-visit reminder, verification status, listing expiry, subscription renewal.

### 3.10 Payments and monetisation

- P0: Pay for boost/premium listing via UPI, cards, netbanking (Razorpay/Cashfree).

- P1: Subscriptions with auto-renew (UPI AutoPay / e-mandate), coupons, referral credits, GST invoices.

- P1: Wallet / credits for lead packs.

### 3.11 Admin panel (web)

- User, listing, agent and builder management; approve/reject/suspend.

- Verification queue with assignment to field and legal teams; SLA dashboard.

- Content moderation: reported listings, chat abuse, auto-flags.

- Master data: cities, wards, colonies, landmarks, DLC rates, property types, units — all configurable (this is how we add new cities without code).

- Pricing plans, coupons, banners, featured slots.

- CMS: blogs, area guides, FAQs, legal pages (SEO).

- Reports: revenue, funnel, city-wise metrics; export.

- Role-based access for admin staff with full audit log.

- Support ticketing with call/chat history.

### 3.12 Field Verifier app

- Assigned visits list with map route, offline mode, geo-fenced check-in, mandatory timestamped photos, checklist, signature/consent of owner, sync when online.

### 3.13 Content and SEO (web)

- Server-rendered pages per city, area, colony and property type ("plots for sale in Piprali Road Sikar").

- Area guides, price trend pages, DLC rate pages, "how to get patta" guides in Hindi — these drive free Google traffic.

- Structured data (schema.org RealEstateListing), sitemaps, fast Core Web Vitals.

## 4. UI/UX and glass design system

The app uses a modern **glassmorphism / "liquid glass"** style — frosted translucent cards over rich property photography and soft gradients — but glass is applied only where it helps, so text stays readable on cheap Android phones in bright Rajasthan sunlight.

### 4.1 Design principles

1.  **Photo first:** large property images are the background; glass panels float on top with price and key specs.

2.  **Trust visible everywhere:** verified badge, RERA chip and "last verified" date on every card.

3.  **Thumb-friendly:** primary actions (Call, WhatsApp, Visit) in a fixed glass bottom bar.

4.  **Hindi-native:** layouts tested with Devanagari text (longer strings, taller line height), not translated afterwards.

5.  **Fast on budget phones:** target smooth 60 fps on a ₹8,000 Android with 3 GB RAM.

### 4.2 Glass tokens

| Token          | Light mode                                                  | Dark mode                   |
|----------------|-------------------------------------------------------------|-----------------------------|
| Glass surface  | white at 55–65% opacity                                     | slate-900 at 45–55% opacity |
| Backdrop blur  | 20–30 px                                                    | 24–32 px                    |
| Border         | 1 px white at 40% (inner highlight)                         | 1 px white at 12%           |
| Shadow         | soft 0 8 32 at 10%                                          | 0 8 32 black at 35%         |
| Corner radius  | cards 20, sheets 28, chips 999 (pill)                       | same                        |
| Brand gradient | Saffron + Teal glow on a sandstone base (see final palette) | muted version               |
| Text on glass  | minimum contrast 4.5:1 (WCAG AA)                            | same                        |

**Final colour palette — Saffron + Teal (approved 1 Dec 2026).** Four alternatives (Royal Blue + Gold, Purple + Pink, Emerald + Mint, Dark Neon) were compared and dropped.

| Role                    | Hex                          | Use                                                 |
|-------------------------|------------------------------|-----------------------------------------------------|
| Primary (deep teal)     | \#0F5F5A                     | Main buttons, links, active tab, verified badge     |
| Primary hover / pressed | \#0A4743                     | Button pressed state                                |
| Accent (saffron)        | \#E8913A                     | Post-property button, progress step, highlights     |
| Accent text             | \#8A4B0F                     | Text on light saffron tints (RERA chip, "New" lead) |
| Background (sandstone)  | \#F3ECE2                     | App background                                      |
| Glow blob — saffron     | \#F2A65A                     | Blurred background shape behind glass               |
| Glow blob — teal        | \#2C8C84                     | Blurred background shape behind glass               |
| Glow blob — sand        | \#E9C9A0                     | Blurred background shape behind glass               |
| Text primary            | \#1B1F23                     | Headings, prices, body                              |
| Text secondary          | \#3E4A54                     | Labels, meta text (passes 4.5:1 on glass)           |
| Glass surface           | white at 58% + 24 px blur    | Cards, bars, sheets                                 |
| Fonts                   | Inter + Noto Sans Devanagari | Latin + Hindi                                       |

- **Fallback:** devices without fast blur (older Android, low-power mode) get a solid 92% opaque surface automatically.

- **Typography:** one family covering Latin + Devanagari (e.g. Noto Sans / Mukta / Inter + Noto Sans Devanagari); sizes 12/14/16/20/28/34.

- **Iconography:** one outline icon set, 24 px grid; custom icons for plot, bigha, patta, RERA.

- **Motion:** 200–300 ms ease transitions, shared-element animation from card to detail page, skeleton loaders (no spinners), haptics on key actions.

- **Dark mode** from day one.

### 4.3 Key screens

Approved mockups of six screens are on the [design canvas](https://claude.ai/artifact/MpdPy7QJbJikZ6XTTEyNTs): Home, Search results, Map view, Property detail, Post property, Agent dashboard. Prices and names on them are sample data.

1.  **Splash + language select** — brand gradient with glass logo.

2.  **Home** — search bar (glass), quick category chips (Plot, Flat, Land, House, Commercial), "Verified near you" carousel, area price trends, new projects, recently viewed.

3.  **Search results** — list/map toggle, sticky glass filter bar, property cards with photo + glass price strip.

4.  **Map view** — full-screen map, price pins, glass bottom sheet preview.

5.  **Property detail** — full-bleed gallery, glass info panel, trust panel, DLC/stamp duty calculator, nearby, similar listings, sticky contact bar.

6.  **Post property wizard** — progress bar, one question per step, voice input button, live preview card.

7.  **Chat & leads** — WhatsApp-like familiarity.

8.  **Partner dashboard** — glass stat cards, lead pipeline (kanban), charts.

9.  **Profile, saved, alerts, subscriptions, settings, help.**

10. **Admin web** — clean data-dense layout (less glass, more tables) for productivity.

### 4.4 UX requirements

- Accessibility: screen-reader labels, dynamic text size, 48 px touch targets, colour-blind safe status colours.

- Empty, loading, error and offline states designed for every screen.

- Onboarding coach-marks for first-time and low-literacy users; icon + text, never icon alone.

- Design built in Figma as a component library (tokens → code via Style Dictionary) so web and mobile stay identical.

- Usability test with 10 real Sikar users (dealers, buyers, older family members) before MVP freeze.

## 5. Technical requirements

### 5.1 Architecture

Start as a **modular monolith** (one deployable, clean module boundaries) on Azure, and split modules into microservices only when load or team size demands it. This keeps MVP cost and speed under control while leaving a clear path to scale.

<img src="media/image1.png" style="width:6in;height:4.44643in" alt="system architecture · 5 apps, 8 API modules, 5 data stores" />

system architecture · 5 apps, 8 API modules, 5 data stores

Each module owns its own tables and talks to others through interfaces and events, so Search, Chat or Media can move to a separate service without rewriting the rest.

### 5.2 Technology stack

| Layer                         | Choice                                                                                                  | Why                                                     |
|-------------------------------|---------------------------------------------------------------------------------------------------------|---------------------------------------------------------|
| Mobile apps                   | React Native (Expo), TypeScript                                                                         | One codebase for Android + iOS; OTA updates             |
| Web (buyer site + SEO)        | Next.js (SSR/ISR), TypeScript                                                                           | Google ranking for area/colony pages                    |
| Admin + partner web           | React / Next.js                                                                                         | Shared component library                                |
| Backend API                   | .NET 9, Clean Architecture, CQRS/MediatR, EF Core                                                       | Proven, fast, strongly typed                            |
| API style                     | REST + OpenAPI; SignalR for real-time chat/notifications                                                | Simple, documented                                      |
| Main database                 | PostgreSQL + PostGIS                                                                                    | Geo queries (radius, polygon, nearby)                   |
| Search                        | Meilisearch (MVP) → OpenSearch/Elasticsearch at scale                                                   | Typo-tolerant Hindi/English search, geo filters, facets |
| Cache / sessions / rate-limit | Redis                                                                                                   | Speed                                                   |
| Messaging / background jobs   | Azure Service Bus + Azure Functions (or Hangfire)                                                       | Image processing, notifications, fraud checks           |
| Media storage                 | Azure Blob Storage + Azure Front Door CDN                                                               | Photos/videos, auto-resize to WebP/AVIF                 |
| Documents (KYC, title papers) | Separate private Blob container, encrypted, short-lived SAS links                                       | Sensitive data isolation                                |
| Maps                          | Google Maps Platform (or Mappls/MapmyIndia for cost + Indian addresses)                                 | Geocoding, places, map tiles                            |
| Analytics                     | PostHog / Mixpanel + GA4; data warehouse later (BigQuery / Synapse)                                     | Funnels, cohorts                                        |
| AI                            | Azure OpenAI / Claude API for listing extraction, descriptions, NL search; Azure Speech for Hindi voice | Product differentiation                                 |

### 5.3 Third-party integrations

- **OTP / SMS:** MSG91 or Twilio (DLT-registered templates required in India).

- **WhatsApp Business API:** via Gupshup / Interakt / Meta Cloud API for alerts and lead sharing.

- **Masked calling:** Exotel / Knowlarity.

- **Push:** Firebase Cloud Messaging + APNs (via Expo).

- **Payments:** Razorpay or Cashfree (UPI, cards, UPI AutoPay subscriptions).

- **KYC:** DigiLocker API, PAN verification via a licensed KYC provider.

- **Email:** SendGrid / Azure Communication Services.

- **Government data:** Raj-RERA, Apna Khata, e-Panjiyan have no public APIs — start with deep links and manual/ops lookup; build structured DLC rate tables in admin; explore official data-sharing later. Never scrape against site terms.

- **e-Sign (phase 2):** Aadhaar e-Sign via Leegality/Digio for agreements.

### 5.4 Core data model (main entities)

- **User**, Role, KycRecord, Consent

- **Organisation** (agency/builder), TeamMember, Subscription, Invoice

- **Location master:** State → District → City/Tehsil → Ward/Village → Colony/Locality → Landmark (each with polygon / geo point)

- **Property** (base) with type-specific details: PlotDetails, FlatDetails, LandDetails (khasra, bigha), CommercialDetails

- **Listing** (a property offered by a user at a price; one property can have several listings — used for duplicate detection)

- **Media**, **Document** (type, file, verification status)

- **Project** (builder), Tower/Phase, Unit/Plot inventory

- **Verification** (level, checklist, verifier, geo-tagged evidence, status history)

- **Lead**, Conversation, Message, SiteVisit, Offer

- **SavedSearch**, Alert, Notification

- **DlcRate** (zone, category, rate, effective date), PriceIndex (area, month, median per gaj)

- **Payment**, Coupon, Wallet/Credit

- **Report/Complaint**, AuditLog

All entities carry CityId/StateId and multi-language fields (name_en, name_hi) so new cities and languages are data, not code.

### 5.5 Security requirements

- OAuth2/OIDC with JWT access + refresh tokens; device binding; OTP rate limits.

- Role-based + attribute-based access (an agent sees only their own leads).

- Encryption: TLS 1.2+ in transit; AES-256 at rest; field-level encryption for PAN/phone/KYC.

- Phone-number masking until the user chooses to reveal; anti-scraping (rate limits, bot detection, watermarking).

- OWASP Top 10 + OWASP Mobile checks; SAST/DAST in CI; yearly third-party pen test.

- Secrets in Azure Key Vault; no secrets in code or app bundle.

- Full audit log for admin actions and document access.

- Backups: daily DB backups, point-in-time restore, geo-redundant storage; tested restore every quarter.

- Data residency: India region (Azure Central India / South India).

### 5.6 DevOps and quality

- Git (GitHub/Azure DevOps), trunk-based branching, PR reviews, conventional commits.

- CI/CD: build, test, lint, security scan, deploy to dev → staging → production with approvals.

- Infrastructure as code (Bicep/Terraform); containerised API (Docker) on Azure Container Apps or App Service.

- Environments: dev, QA, staging, production; seeded test data.

- Testing: unit (70%+ coverage on domain), integration, API contract, E2E (Playwright web, Maestro/Detox mobile), load tests (k6).

- Monitoring: Application Insights / OpenTelemetry, structured logs, uptime checks, alerts to on-call; Sentry/Crashlytics for app crashes.

- Feature flags and staged rollouts (5% → 25% → 100%); OTA updates for JS-only fixes.

- App-store readiness: privacy labels, data-safety form, screenshots in Hindi + English.

### 5.7 Scalability plan

| Stage       | Users         | Setup                                                                                                                                                         |
|-------------|---------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------|
| MVP (Sikar) | up to 50k MAU | Modular monolith, 1 Postgres, Meilisearch, Redis, CDN                                                                                                         |
| Rajasthan   | up to 1M MAU  | Read replicas, autoscaling API, search cluster, queue-based workers, city-wise caching                                                                        |
| Multi-state | 5M+ MAU       | Split hot modules (search, chat, media, notifications) into services; OpenSearch cluster; event streaming (Kafka/Event Hubs); data warehouse; multi-region DR |

## 6. Delivery plan

### 6.1 Non-functional requirements

| Area                | Target                                                                    |
|---------------------|---------------------------------------------------------------------------|
| App start (cold)    | under 2.5 s on a mid-range Android                                        |
| Search response     | p95 under 300 ms                                                          |
| API response        | p95 under 500 ms                                                          |
| Image load          | first image under 1 s on 4G (CDN + WebP/AVIF)                             |
| Uptime              | 99.5% MVP → 99.9% at scale                                                |
| App size            | under 40 MB download                                                      |
| Offline             | saved listings and verifier app work offline                              |
| Crash-free sessions | 99.5%+                                                                    |
| Languages           | Hindi + English at launch; i18n ready for Marwari, Gujarati, Punjabi etc. |
| Data recovery       | RPO 15 min, RTO 4 h                                                       |

### 6.2 Roadmap

| Phase                    | Duration    | Scope                                                                                                                      | Exit criteria                                      |
|--------------------------|-------------|----------------------------------------------------------------------------------------------------------------------------|----------------------------------------------------|
| 0\. Discovery & design   | 4–6 weeks   | Dealer interviews, brand, Figma design system, clickable prototype, legal opinion                                          | 20 dealers signed up for beta; design approved     |
| 1\. MVP                  | 12–14 weeks | Sections marked P0: accounts, listing, search, map, detail, chat/calls, basic verification, boost payments, admin, SEO web | 2,000 listings live; app on Play Store + App Store |
| 2\. Trust & monetise     | 8–10 weeks  | P1: KYC, document + site verification, partner CRM, subscriptions, DLC/stamp-duty tools, alerts, loan referrals, voice     | First 100 paying agents; 4.5 store rating          |
| 3\. Shekhawati expansion | 3–4 months  | Jhunjhunu, Churu, Nagaur; builder inventory module; legal services                                                         | 3 cities profitable at unit level                  |
| 4\. Rajasthan scale      | 6–12 months | All district HQs, AI search/recommendations, price index product, rentals                                                  | Series A ready metrics                             |

### 6.3 Team

**MVP team (about 10–12 people):**

- 1 Product owner / founder (you), 1 UI/UX designer

- 2 backend (.NET), 2 React Native, 1 web (Next.js), 1 QA, 0.5 DevOps

- 2–3 field verifiers + 1 legal/document executive (Sikar)

- 1–2 sales for dealer/builder onboarding, 1 support/ops

**At scale add:** data/ML engineer, security lead, city managers, growth/marketing team, customer success.

### 6.4 Budget estimate (first 12 months, Sikar + MVP)

Rough planning ranges, to refine after Phase 0:

| Item                                                   | Approx. range (₹)              |
|--------------------------------------------------------|--------------------------------|
| Product, design, development team                      | 40–65 lakh                     |
| Cloud, maps, SMS/WhatsApp, telephony, third-party APIs | 6–12 lakh                      |
| Field + legal + sales staff (Sikar)                    | 15–25 lakh                     |
| Marketing & launch                                     | 10–20 lakh                     |
| Legal, company, trademark, compliance, pen-test        | 3–6 lakh                       |
| Office & misc.                                         | 3–5 lakh                       |
| **Total**                                              | **about 77 lakh – 1.33 crore** |

Cost saver: Zadon Technology builds the product in-house, which cuts the development line sharply versus outsourcing.

### 6.5 Risks and mitigations

| Risk                                      | Impact | Mitigation                                                                      |
|-------------------------------------------|--------|---------------------------------------------------------------------------------|
| Fake / duplicate listings kill trust      | High   | Verification levels, duplicate detection, listing expiry, penalties for agents  |
| Dealers see us as a threat                | High   | Position as their tool (CRM, leads); free tier; local relationships             |
| Title disputes on a listed property       | High   | Clear disclaimers; paid lawyer title report; never claim legal guarantee        |
| National portals enter Sikar aggressively | Medium | Local depth (patta, DLC, Hindi, field verification) is hard to copy fast        |
| Regulatory change (RERA ad rules, DPDP)   | Medium | Lawyer on retainer; compliance fields configurable in admin                     |
| Low digital literacy of older users       | Medium | Voice, Hindi, WhatsApp flows, assisted listing by field staff                   |
| Cash burn before monetisation             | Medium | Charge agents from month 3; services revenue early; city-by-city unit economics |

### 6.6 Open questions

- Domain (zadonestates .com / .in) and trademark filing for "Zadon Estates" in classes 36, 9 and 42.

- Platform-only vs. RERA-registered agent model at launch.

- Google Maps vs. Mappls (cost vs. coverage test in Sikar villages).

- Include rentals/PG near coaching hubs in MVP or phase 2?

## 7. Engineering kickoff — start here

The team starts with Phase 0 + Sprint 0 now and builds the P0 scope in section 3 using the approved [design canvas](https://claude.ai/artifact/MpdPy7QJbJikZ6XTTEyNTs) and the palette in section 4.2.

All business rules, state flows, permissions, logging, audit log and test scenarios are in the [Engineering Rulebook & Test Plan](https://claude.ai/artifact/E42kqDbD8MS3fyZZTTBahy). Every repo also carries a CLAUDE.md with the coding rules Claude must follow. No code is written without a rule ID from the rulebook.

### 7.1 Decisions already locked

| Topic                   | Decision                                                                                          |
|-------------------------|---------------------------------------------------------------------------------------------------|
| Product name            | Zadon Estates                                                                                     |
| Launch city             | Sikar; multi-city data model from day one                                                         |
| Platforms               | Android, iOS (React Native / Expo), web (Next.js), admin (React)                                  |
| Backend                 | .NET 9 modular monolith, PostgreSQL + PostGIS, Redis, Meilisearch, Azure (India region)           |
| Design                  | Glass UI, Saffron + Teal palette, Inter + Noto Sans Devanagari, light mode first, dark mode in P1 |
| Languages               | Hindi + English at launch                                                                         |
| Business role at launch | Listing platform (intermediary); no token money held by us                                        |

### 7.2 Sprint 0 (first 2 weeks)

- [ ] Create repos: zadon-estates-api, zadon-estates-mobile, zadon-estates-web, zadon-estates-admin, zadon-estates-infra

- [ ] Set up Azure subscription, resource groups (dev, staging, prod), Key Vault, CI/CD pipelines

- [ ] Scaffold .NET solution with module folders: Identity, Listings, Search, Leads, Verification, Payments, Notifications, Admin

- [ ] Scaffold Expo app with navigation, theme tokens from section 4.2, Hindi/English i18n

- [ ] Build Figma component library from the design canvas (buttons, glass card, chips, inputs, tab bar)

- [ ] Location master data: Sikar wards, colonies, landmarks with coordinates

- [ ] Accounts: Google Play, Apple Developer, MSG91 (DLT templates), Razorpay test mode, Google Maps / Mappls keys

- [ ] Write the database schema for the entities in section 5.4 and review it

- [ ] Define API conventions, error format, logging, and the Definition of Done

### 7.3 MVP build order (Sprints 1–7, two weeks each)

1.  Auth (phone OTP), profiles, roles, language choice

2.  Post property wizard + media upload + admin approval

3.  Search, filters, map view (PostGIS + Meilisearch)

4.  Property detail page, save, share to WhatsApp, report listing

5.  Chat, masked calling, lead inbox

6.  Basic verification workflow (admin + field verifier app), boost payments

7.  SEO web pages, notifications, hardening, beta with 20 Sikar dealers, store release

### 7.4 Definition of Done (every story)

- Matches the design canvas and works in Hindi and English

- Unit + integration tests pass; no critical security or lint issues

- API documented in OpenAPI; analytics events added

- Reviewed by one other engineer and tested by QA on a low-end Android phone

- Deployed to staging behind a feature flag

### Sources

- [RERA Rajasthan advertisement rules (TaxGuru)](https://taxguru.in/?p=675799)

- [Raj-RERA QR code in ads (Patrika, July 2026)](https://www.patrika.com/jaipur-news/real-estate-news-rera-big-decision-the-game-of-tempting-promises-will-not-work-qr-code-will-be-mandatory-in-advertisements-19628612)

- [Apna Khata / e-Dharti services (Bajaj Finserv)](https://www.bajajfinserv.in/land-record-search-by-name-rajasthan)

- [e-Panjiyan DLC rate services (Housing.com)](https://housing.com/news/igrs-rajasthan)
