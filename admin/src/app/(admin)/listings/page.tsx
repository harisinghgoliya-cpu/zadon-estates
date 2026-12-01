import { ListingsModerationTable } from '@/components/listings/ListingsModerationTable';

export default function ListingsPage() {
  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <h2 className="text-2xl font-bold text-gray-800">Listings</h2>
        <div className="flex gap-2">
          <button className="px-3 py-2 text-sm bg-orange-100 text-orange-700 rounded-lg font-medium">In Review (23)</button>
          <button className="px-3 py-2 text-sm text-gray-600 hover:bg-gray-100 rounded-lg">All Listings</button>
        </div>
      </div>
      <ListingsModerationTable />
    </div>
  );
}
