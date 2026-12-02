'use client';
import { useState, useCallback } from 'react';
import { useInfiniteQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { listingsApi, type PendingListing, type PendingListingsPage } from '@/lib/api';
import { Modal } from '@/components/ui/Modal';
import { CheckCircle, XCircle, Loader2 } from 'lucide-react';

function formatPrice(paise: number) {
  const rupees = paise / 100;
  if (rupees >= 1_00_00_000) return `₹${(rupees / 1_00_00_000).toFixed(1)} Cr`;
  if (rupees >= 1_00_000) return `₹${(rupees / 1_00_000).toFixed(1)} L`;
  return `₹${rupees.toLocaleString('en-IN')}`;
}

function timeAgo(iso: string) {
  const diff = Date.now() - new Date(iso).getTime();
  const mins = Math.floor(diff / 60_000);
  if (mins < 60) return `${mins}m ago`;
  const hrs = Math.floor(mins / 60);
  if (hrs < 24) return `${hrs}h ago`;
  return `${Math.floor(hrs / 24)}d ago`;
}

type ActionType = 'approve' | 'reject';

interface ActionModal {
  listing: PendingListing;
  type: ActionType;
}

export default function ListingsPage() {
  const qc = useQueryClient();
  const [modal, setModal] = useState<ActionModal | null>(null);
  const [reason, setReason] = useState('');
  const [reasonError, setReasonError] = useState('');

  const {
    data,
    fetchNextPage,
    hasNextPage,
    isFetchingNextPage,
    isLoading,
    error,
  } = useInfiniteQuery<PendingListingsPage>({
    queryKey: ['pending-listings'],
    queryFn: ({ pageParam }) =>
      listingsApi
        .getPending(pageParam as string | undefined)
        .then((r) => r.data),
    getNextPageParam: (last) => last.hasMore ? last.nextCursor : undefined,
    initialPageParam: undefined,
  });

  const mutation = useMutation({
    mutationFn: ({ id, type, reason }: { id: string; type: ActionType; reason: string }) =>
      type === 'approve'
        ? listingsApi.approve(id, reason)
        : listingsApi.reject(id, reason),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['pending-listings'] });
      qc.invalidateQueries({ queryKey: ['dashboard-stats'] });
      closeModal();
    },
  });

  const openModal = useCallback((listing: PendingListing, type: ActionType) => {
    setModal({ listing, type });
    setReason('');
    setReasonError('');
  }, []);

  const closeModal = useCallback(() => {
    if (mutation.isPending) return;
    setModal(null);
    setReason('');
    setReasonError('');
  }, [mutation.isPending]);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (reason.trim().length < 10) {
      setReasonError('Reason must be at least 10 characters.');
      return;
    }
    if (!modal) return;
    mutation.mutate({ id: modal.listing.id, type: modal.type, reason: reason.trim() });
  }

  const allItems = data?.pages.flatMap((p) => p.items) ?? [];

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-2xl font-bold text-gray-800">Listings Review</h2>
          <p className="text-gray-500 text-sm mt-1">Pending submissions awaiting moderation</p>
        </div>
      </div>

      {error && (
        <div className="bg-red-50 border border-red-200 text-red-700 text-sm px-4 py-3 rounded-xl">
          Could not load listings. Please refresh.
        </div>
      )}

      <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
        {isLoading ? (
          <div className="flex items-center justify-center py-20">
            <Loader2 size={32} className="animate-spin text-[#0F5F5A]" />
          </div>
        ) : allItems.length === 0 ? (
          <div className="text-center py-20 text-gray-500">
            <CheckCircle size={40} className="mx-auto mb-3 text-green-400" />
            <p className="font-medium">No pending listings</p>
            <p className="text-sm">All caught up!</p>
          </div>
        ) : (
          <table className="w-full text-sm">
            <thead className="bg-gray-50 border-b border-gray-200">
              <tr>
                <th className="px-4 py-3 text-left font-medium text-gray-600">Title</th>
                <th className="px-4 py-3 text-left font-medium text-gray-600">Type</th>
                <th className="px-4 py-3 text-left font-medium text-gray-600">Price</th>
                <th className="px-4 py-3 text-left font-medium text-gray-600">Posted By</th>
                <th className="px-4 py-3 text-left font-medium text-gray-600">City</th>
                <th className="px-4 py-3 text-left font-medium text-gray-600">Submitted</th>
                <th className="px-4 py-3 text-left font-medium text-gray-600">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {allItems.map((listing) => (
                <tr key={listing.id} className="hover:bg-gray-50 transition-colors">
                  <td className="px-4 py-3">
                    <div className="font-medium text-gray-800">{listing.title}</div>
                    <div className="text-xs text-gray-400">{listing.id.slice(0, 8)}…</div>
                  </td>
                  <td className="px-4 py-3 text-gray-600">{listing.propertyType}</td>
                  <td className="px-4 py-3 text-gray-800 font-medium">
                    {formatPrice(listing.priceInPaise)}
                  </td>
                  <td className="px-4 py-3 text-gray-600">{listing.postedByName}</td>
                  <td className="px-4 py-3 text-gray-600">{listing.cityName}</td>
                  <td className="px-4 py-3 text-gray-500 text-xs">{timeAgo(listing.submittedAt)}</td>
                  <td className="px-4 py-3">
                    <div className="flex gap-2">
                      <button
                        onClick={() => openModal(listing, 'approve')}
                        className="flex items-center gap-1 px-2.5 py-1.5 text-xs bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors font-medium"
                      >
                        <CheckCircle size={12} />
                        Approve
                      </button>
                      <button
                        onClick={() => openModal(listing, 'reject')}
                        className="flex items-center gap-1 px-2.5 py-1.5 text-xs bg-red-50 text-red-600 border border-red-200 rounded-lg hover:bg-red-100 transition-colors font-medium"
                      >
                        <XCircle size={12} />
                        Reject
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {hasNextPage && (
        <div className="flex justify-center pt-2">
          <button
            onClick={() => fetchNextPage()}
            disabled={isFetchingNextPage}
            className="px-6 py-2 text-sm bg-white border border-gray-200 rounded-lg hover:bg-gray-50 font-medium text-gray-700 disabled:opacity-60 flex items-center gap-2"
          >
            {isFetchingNextPage && <Loader2 size={14} className="animate-spin" />}
            Load more
          </button>
        </div>
      )}

      {/* Approve / Reject Modal */}
      <Modal
        open={!!modal}
        title={modal?.type === 'approve' ? 'Approve Listing' : 'Reject Listing'}
        onClose={closeModal}
      >
        {modal && (
          <form onSubmit={handleSubmit} className="space-y-4">
            <div className="bg-gray-50 rounded-lg px-4 py-3 text-sm">
              <p className="font-medium text-gray-800">{modal.listing.title}</p>
              <p className="text-gray-500 text-xs mt-0.5">
                {modal.listing.propertyType} · {modal.listing.cityName} ·{' '}
                {formatPrice(modal.listing.priceInPaise)}
              </p>
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                {modal.type === 'approve' ? 'Approval note' : 'Rejection reason'}{' '}
                <span className="text-gray-400 font-normal">(min 10 characters)</span>
              </label>
              <textarea
                value={reason}
                onChange={(e) => { setReason(e.target.value); setReasonError(''); }}
                placeholder={
                  modal.type === 'approve'
                    ? 'e.g. All documents verified, listing meets guidelines.'
                    : 'e.g. Insufficient photos, price appears incorrect.'
                }
                rows={3}
                className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-[#0F5F5A] resize-none"
              />
              {reasonError && (
                <p className="text-xs text-red-600 mt-1">{reasonError}</p>
              )}
            </div>

            {mutation.error && (
              <p className="text-sm text-red-600 bg-red-50 px-3 py-2 rounded-lg">
                Action failed. Please try again.
              </p>
            )}

            <div className="flex gap-3 pt-1">
              <button
                type="button"
                onClick={closeModal}
                disabled={mutation.isPending}
                className="flex-1 px-4 py-2 text-sm border border-gray-200 rounded-lg hover:bg-gray-50 font-medium text-gray-700 disabled:opacity-60"
              >
                Cancel
              </button>
              <button
                type="submit"
                disabled={mutation.isPending}
                className={`flex-1 px-4 py-2 text-sm text-white rounded-lg font-medium flex items-center justify-center gap-2 disabled:opacity-60 ${
                  modal.type === 'approve'
                    ? 'bg-green-600 hover:bg-green-700'
                    : 'bg-red-600 hover:bg-red-700'
                }`}
              >
                {mutation.isPending && <Loader2 size={14} className="animate-spin" />}
                {modal.type === 'approve' ? 'Approve' : 'Reject'}
              </button>
            </div>
          </form>
        )}
      </Modal>
    </div>
  );
}
