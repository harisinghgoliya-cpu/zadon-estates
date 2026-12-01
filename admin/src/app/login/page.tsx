export default function LoginPage() {
  return (
    <div className="min-h-screen bg-gray-900 flex items-center justify-center">
      <div className="bg-white rounded-2xl p-8 w-full max-w-sm shadow-2xl">
        <h1 className="text-2xl font-bold text-gray-800 mb-2">Admin Sign In</h1>
        <p className="text-gray-500 text-sm mb-6">Zadon Estates — Staff Portal</p>
        <form className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Email</label>
            <input type="email" placeholder="staff@zadontechnology.com" className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm" />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Password</label>
            <input type="password" className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm" />
          </div>
          <button type="submit" className="w-full bg-teal-700 text-white py-2 rounded-lg font-semibold hover:bg-teal-800">Sign In</button>
        </form>
        <p className="text-xs text-gray-400 mt-4 text-center">2FA required after sign in</p>
      </div>
    </div>
  );
}
