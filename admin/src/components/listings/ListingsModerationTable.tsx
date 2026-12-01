'use client';

type ListingStatus = 'pending' | 'approved' | 'rejected' | 'flagged';

interface Listing {
  id: string;
  title: string;
  type: string;
  postedBy: string;
  city: string;
  status: ListingStatus;
  submittedAt: string;
}

const stubListings: Listing[] = [
  { id: 'L001', title: 'Plot in Piprali Road', type: 'Plot', postedBy: 'Ramesh Sharma', city: 'Sikar', status: 'pending', submittedAt: '2024-01-15 10:30' },
  { id: 'L002', title: '3BHK Flat Near Bus Stand', type: 'Apartment', postedBy: 'Sunita Verma', city: 'Sikar', status: 'pending', submittedAt: '2024-01-15 09:15' },
  { id: 'L003', title: 'Commercial Shop Fatehpur Road', type: 'Commercial', postedBy: 'Dinesh Agarwal', city: 'Fatehpur', status: 'flagged', submittedAt: '2024-01-14 16:45' },
  { id: 'L004', title: 'Agricultural Land 5 Bigha', type: 'Land', postedBy: 'Mohan Prajapat', city: 'Neem Ka Thana', status: 'pending', submittedAt: '2024-01-14 14:20' },
  { id: 'L005', title: 'Office Space 1st Floor', type: 'Commercial', postedBy: 'Kavita Joshi', city: 'Sikar', status: 'approved', submittedAt: '2024-01-13 11:00' },
];

const statusStyles: Record<ListingStatus, string> = {
  pending: 'bg-yellow-100 text-yellow-700',
  approved: 'bg-green-100 text-green-700',
  rejected: 'bg-red-100 text-red-700',
  flagged: 'bg-orange-100 text-orange-700',
};

export function ListingsModerationTable() {
  return (
    <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
      <table className="w-full text-sm">
        <thead className="bg-gray-50 border-b border-gray-200">
          <tr>
            <th className="px-4 py-3 text-left font-medium text-gray-600">Title</th>
            <th className="px-4 py-3 text-left font-medium text-gray-600">Type</th>
            <th className="px-4 py-3 text-left font-medium text-gray-600">Posted By</th>
            <th className="px-4 py-3 text-left font-medium text-gray-600">City</th>
            <th className="px-4 py-3 text-left font-medium text-gray-600">Status</th>
            <th className="px-4 py-3 text-left font-medium text-gray-600">Submitted At</th>
            <th className="px-4 py-3 text-left font-medium text-gray-600">Actions</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-gray-100">
          {stubListings.map((listing) => (
            <tr key={listing.id} className="hover:bg-gray-50 transition-colors">
              <td className="px-4 py-3">
                <div className="font-medium text-gray-800">{listing.title}</div>
                <div className="text-xs text-gray-400">#{listing.id}</div>
              </td>
              <td className="px-4 py-3 text-gray-600">{listing.type}</td>
              <td className="px-4 py-3 text-gray-600">{listing.postedBy}</td>
              <td className="px-4 py-3 text-gray-600">{listing.city}</td>
              <td className="px-4 py-3">
                <span className={`px-2 py-1 rounded-full text-xs font-medium ${statusStyles[listing.status]}`}>
                  {listing.status}
                </span>
              </td>
              <td className="px-4 py-3 text-gray-500 text-xs">{listing.submittedAt}</td>
              <td className="px-4 py-3">
                <div className="flex gap-2">
                  <button className="px-2 py-1 text-xs bg-green-600 text-white rounded hover:bg-green-700 transition-colors">
                    Approve
                  </button>
                  <button className="px-2 py-1 text-xs bg-red-100 text-red-600 rounded hover:bg-red-200 transition-colors">
                    Reject
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
