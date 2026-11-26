import { NavLink } from "react-router-dom";
import {
  LayoutDashboard,
  FileText,
  Users,
  Settings,
  Bot,
} from "lucide-react";

function Sidebar() {
  return (
    <aside className="sidebar">
      <div className="sidebar-brand">
        <div className="brand-icon">
          <Bot size={23} />
        </div>

        <div>
          <h2>WorkSpace</h2>
          <span>Human + AI Collaboration</span>
        </div>
      </div>

      <div className="sidebar-section">
        <p className="sidebar-heading">WORKSPACE</p>

        <NavLink to="/" className="sidebar-link">
          <LayoutDashboard size={19} />
          <span>Dashboard</span>
        </NavLink>

        <NavLink to="/" className="sidebar-link">
          <FileText size={19} />
          <span>My Documents</span>
        </NavLink>

        <div className="sidebar-link disabled-link">
          <Users size={19} />
          <span>Shared with me</span>
        </div>
      </div>

      <div className="sidebar-bottom">
        <div className="sidebar-link disabled-link">
          <Settings size={19} />
          <span>Settings</span>
        </div>

        <div className="profile-card">
          <div className="profile-avatar">U</div>
          <div>
            <strong>Workspace User</strong>
            <span>Personal Workspace</span>
          </div>
        </div>
      </div>
    </aside>
  );
}

export default Sidebar;