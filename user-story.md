Below are **sample User Stories for a Blogging Management System** written in **Agile format**.

Standard format:

> **As a [role], I want [feature], so that [benefit].**

---

# 1. Guest User Stories

### View Blogs

**User Story**

> As a **guest user**, I want to **view published blog posts**, so that I can read content without creating an account.

**Acceptance Criteria**

- User can access blog homepage
- User can open individual blog posts
- Only **published posts** are visible

---

### Search Blogs

**User Story**

> As a **guest user**, I want to **search blog posts**, so that I can quickly find topics I am interested in.

**Acceptance Criteria**

- Search by keywords
- Results show matching blogs
- Clicking result opens blog page

---

# 2. Author User Stories

### Register Account

**User Story**

> As a **new user**, I want to **register an account**, so that I can start writing blogs.

**Acceptance Criteria**

- User enters name, email, password
- Email must be unique
- Account created successfully

---

### Create Blog Post

**User Story**

> As an **author**, I want to **create a new blog post**, so that I can publish my content.

**Acceptance Criteria**

- Author can enter title and content
- Author can add tags and category
- Author can save post as **draft**

---

### Edit Own Blog

**User Story**

> As an **author**, I want to **edit my blog posts**, so that I can update or correct my content.

**Acceptance Criteria**

- Author can edit only **their own posts**
- Changes can be saved as draft or republished

---

### Delete Own Blog

**User Story**

> As an **author**, I want to **delete my blog posts**, so that I can remove outdated content.

**Acceptance Criteria**

- Author can delete only their posts
- Deleted post no longer appears publicly

---

### Publish Blog

**User Story**

> As an **author**, I want to **publish my blog post**, so that readers can see it online.

**Acceptance Criteria**

- Author can publish from draft
- Post becomes visible on the website

---

# 3. Editor User Stories (Optional Workflow)

### Review Blog Posts

**User Story**

> As an **editor**, I want to **review submitted blog posts**, so that I can ensure content quality before publishing.

**Acceptance Criteria**

- Editor can see **pending posts**
- Editor can read full content

---

### Approve Blog Post

**User Story**

> As an **editor**, I want to **approve blog posts**, so that high-quality content gets published.

**Acceptance Criteria**

- Editor clicks approve
- Blog becomes published

---

### Reject Blog Post

**User Story**

> As an **editor**, I want to **reject blog posts**, so that authors can improve their content.

**Acceptance Criteria**

- Editor adds rejection comment
- Post returns to author as draft

---

# 4. Admin User Stories

### Manage Users

**User Story**

> As an **admin**, I want to **manage users**, so that I can control who can write blogs.

**Acceptance Criteria**

- Admin can view user list
- Admin can activate or deactivate users

---

### Manage Categories

**User Story**

> As an **admin**, I want to **create blog categories**, so that blogs are organized by topics.

**Acceptance Criteria**

- Admin can add category
- Category appears when creating blogs

---

### Delete Inappropriate Content

**User Story**

> As an **admin**, I want to **remove inappropriate blog posts**, so that the platform maintains quality and safety.

**Acceptance Criteria**

- Admin can delete any post
- Deleted post removed from public view

---

# 5. Comment System User Stories

### Add Comment

**User Story**

> As a **reader**, I want to **comment on blog posts**, so that I can share my thoughts.

**Acceptance Criteria**

- User enters comment text
- Comment appears under the blog

---

### Moderate Comments

**User Story**

> As an **admin**, I want to **moderate comments**, so that spam or abusive content is removed.

**Acceptance Criteria**

- Admin can delete comments
- Spam comments can be flagged

---

# 6. Dashboard User Story

### View Author Dashboard

**User Story**

> As an **author**, I want to **view a dashboard of my blog posts**, so that I can track my drafts and published posts.

**Acceptance Criteria**

- Dashboard shows
  - Draft posts
  - Published posts
  - Total views

---

# Example User Story with Priority

| ID    | User Story                | Priority |
| ----- | ------------------------- | -------- |
| US-01 | Guest can view blog posts | High     |
| US-02 | Author can create blog    | High     |
| US-03 | Author can edit blog      | High     |
| US-04 | Author can delete blog    | High     |
| US-05 | Editor can approve blog   | Medium   |
| US-06 | Admin can manage users    | High     |

---

✅ In a **real Agile project**, this would be organized into:

- **Epic → Feature → User Story**

Example:

```
Epic: Blog Management

Feature: Post Creation

User Story: Author creates blog post
```

---
