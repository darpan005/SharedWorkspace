import { Search, Plus } from "lucide-react";

function Header({ searchTerm, setSearchTerm, onCreate }) {
  return (
    <header className="header">
      <div>
        <h1>My Workspace</h1>
        <p>Manage your documents and collaborate with AI agents.</p>
      </div>

      <div className="header-actions">
        <div className="search-box">
          <Search size={18} />

          <input
            type="text"
            placeholder="Search documents..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>

        <button className="primary-button" onClick={onCreate}>
          <Plus size={18} />
          New Document
        </button>
      </div>
    </header>
  );
}

export default Header;