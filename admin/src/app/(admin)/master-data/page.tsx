'use client';
import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  masterDataApi,
  type City,
  type Locality,
  type CreateCityBody,
  type CreateLocalityBody,
} from '@/lib/api';
import { Modal } from '@/components/ui/Modal';
import { Plus, Loader2, MapPin } from 'lucide-react';

// ── Add City Modal ───────────────────────────────────────────────────────────

function AddCityModal({
  open,
  onClose,
}: {
  open: boolean;
  onClose: () => void;
}) {
  const qc = useQueryClient();
  const [form, setForm] = useState<CreateCityBody>({
    name: '',
    nameHi: '',
    lat: 0,
    lng: 0,
    pinCodePrefix: '',
  });
  const [formError, setFormError] = useState('');

  const mutation = useMutation({
    mutationFn: (body: CreateCityBody) => masterDataApi.createCity(body),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['cities'] });
      onClose();
    },
  });

  function set<K extends keyof CreateCityBody>(k: K, v: CreateCityBody[K]) {
    setForm((f) => ({ ...f, [k]: v }));
    setFormError('');
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!form.name.trim() || !form.nameHi.trim() || !form.pinCodePrefix.trim()) {
      setFormError('Name, Hindi name, and PIN prefix are required.');
      return;
    }
    mutation.mutate(form);
  }

  return (
    <Modal open={open} title="Add City" onClose={onClose}>
      <form onSubmit={handleSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-gray-600 mb-1">Name (English)</label>
            <input
              value={form.name}
              onChange={(e) => set('name', e.target.value)}
              placeholder="Sikar"
              className="w-full px-3 py-2 text-sm border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-gray-600 mb-1">Name (Hindi)</label>
            <input
              value={form.nameHi}
              onChange={(e) => set('nameHi', e.target.value)}
              placeholder="सीकर"
              className="w-full px-3 py-2 text-sm border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
              required
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-gray-600 mb-1">Latitude</label>
            <input
              type="number"
              step="any"
              value={form.lat || ''}
              onChange={(e) => set('lat', parseFloat(e.target.value) || 0)}
              placeholder="27.6094"
              className="w-full px-3 py-2 text-sm border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-gray-600 mb-1">Longitude</label>
            <input
              type="number"
              step="any"
              value={form.lng || ''}
              onChange={(e) => set('lng', parseFloat(e.target.value) || 0)}
              placeholder="75.1397"
              className="w-full px-3 py-2 text-sm border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
            />
          </div>
        </div>
        <div>
          <label className="block text-xs font-medium text-gray-600 mb-1">PIN Code Prefix</label>
          <input
            value={form.pinCodePrefix}
            onChange={(e) => set('pinCodePrefix', e.target.value)}
            placeholder="332"
            maxLength={6}
            className="w-full px-3 py-2 text-sm border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
            required
          />
        </div>

        {formError && (
          <p className="text-xs text-red-600 bg-red-50 px-3 py-2 rounded-lg">{formError}</p>
        )}
        {mutation.error && (
          <p className="text-xs text-red-600 bg-red-50 px-3 py-2 rounded-lg">
            Failed to create city. Please try again.
          </p>
        )}

        <div className="flex gap-3 pt-1">
          <button
            type="button"
            onClick={onClose}
            disabled={mutation.isPending}
            className="flex-1 px-4 py-2 text-sm border border-gray-200 rounded-lg hover:bg-gray-50 font-medium text-gray-700 disabled:opacity-60"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={mutation.isPending}
            className="flex-1 px-4 py-2 text-sm bg-[#0F5F5A] text-white rounded-lg font-medium flex items-center justify-center gap-2 hover:bg-[#0A4743] disabled:opacity-60"
          >
            {mutation.isPending && <Loader2 size={14} className="animate-spin" />}
            Add City
          </button>
        </div>
      </form>
    </Modal>
  );
}

// ── Add Locality Modal ───────────────────────────────────────────────────────

function AddLocalityModal({
  open,
  cityId,
  onClose,
}: {
  open: boolean;
  cityId: string;
  onClose: () => void;
}) {
  const qc = useQueryClient();
  const [form, setForm] = useState<Omit<CreateLocalityBody, 'cityId'>>({
    name: '',
    nameHi: '',
    lat: 0,
    lng: 0,
  });
  const [formError, setFormError] = useState('');

  const mutation = useMutation({
    mutationFn: (body: CreateLocalityBody) => masterDataApi.createLocality(body),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['localities', cityId] });
      onClose();
    },
  });

  function set<K extends keyof typeof form>(k: K, v: (typeof form)[K]) {
    setForm((f) => ({ ...f, [k]: v }));
    setFormError('');
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!form.name.trim() || !form.nameHi.trim()) {
      setFormError('Both name and Hindi name are required.');
      return;
    }
    mutation.mutate({ cityId, ...form });
  }

  return (
    <Modal open={open} title="Add Locality" onClose={onClose}>
      <form onSubmit={handleSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-gray-600 mb-1">Name (English)</label>
            <input
              value={form.name}
              onChange={(e) => set('name', e.target.value)}
              placeholder="Piprali Road"
              className="w-full px-3 py-2 text-sm border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-gray-600 mb-1">Name (Hindi)</label>
            <input
              value={form.nameHi}
              onChange={(e) => set('nameHi', e.target.value)}
              placeholder="पीपराली रोड"
              className="w-full px-3 py-2 text-sm border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
              required
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-gray-600 mb-1">Latitude</label>
            <input
              type="number"
              step="any"
              value={form.lat || ''}
              onChange={(e) => set('lat', parseFloat(e.target.value) || 0)}
              className="w-full px-3 py-2 text-sm border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-gray-600 mb-1">Longitude</label>
            <input
              type="number"
              step="any"
              value={form.lng || ''}
              onChange={(e) => set('lng', parseFloat(e.target.value) || 0)}
              className="w-full px-3 py-2 text-sm border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
            />
          </div>
        </div>

        {formError && (
          <p className="text-xs text-red-600 bg-red-50 px-3 py-2 rounded-lg">{formError}</p>
        )}
        {mutation.error && (
          <p className="text-xs text-red-600 bg-red-50 px-3 py-2 rounded-lg">
            Failed to create locality. Please try again.
          </p>
        )}

        <div className="flex gap-3 pt-1">
          <button
            type="button"
            onClick={onClose}
            disabled={mutation.isPending}
            className="flex-1 px-4 py-2 text-sm border border-gray-200 rounded-lg hover:bg-gray-50 font-medium text-gray-700 disabled:opacity-60"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={mutation.isPending}
            className="flex-1 px-4 py-2 text-sm bg-[#0F5F5A] text-white rounded-lg font-medium flex items-center justify-center gap-2 hover:bg-[#0A4743] disabled:opacity-60"
          >
            {mutation.isPending && <Loader2 size={14} className="animate-spin" />}
            Add Locality
          </button>
        </div>
      </form>
    </Modal>
  );
}

// ── Main Page ────────────────────────────────────────────────────────────────

export default function MasterDataPage() {
  const [addCityOpen, setAddCityOpen] = useState(false);
  const [addLocalityOpen, setAddLocalityOpen] = useState(false);
  const [selectedCityId, setSelectedCityId] = useState<string>('');

  const { data: cities, isLoading: citiesLoading } = useQuery<City[]>({
    queryKey: ['cities'],
    queryFn: () => masterDataApi.getCities().then((r) => r.data),
  });

  const { data: localities, isLoading: localitiesLoading } = useQuery<Locality[]>({
    queryKey: ['localities', selectedCityId],
    queryFn: () =>
      masterDataApi.getLocalities(selectedCityId).then((r) => r.data),
    enabled: !!selectedCityId,
  });

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold text-gray-800">Master Data</h2>
        <p className="text-gray-500 text-sm mt-1">Manage cities and localities</p>
      </div>

      {/* Cities */}
      <section>
        <div className="flex items-center justify-between mb-3">
          <h3 className="text-lg font-semibold text-gray-700 flex items-center gap-2">
            <MapPin size={18} className="text-[#0F5F5A]" />
            Cities
          </h3>
          <button
            onClick={() => setAddCityOpen(true)}
            className="flex items-center gap-2 px-3 py-2 bg-[#0F5F5A] text-white text-sm rounded-lg hover:bg-[#0A4743] font-medium"
          >
            <Plus size={16} />
            Add City
          </button>
        </div>

        <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
          {citiesLoading ? (
            <div className="flex items-center justify-center py-12">
              <Loader2 size={28} className="animate-spin text-[#0F5F5A]" />
            </div>
          ) : !cities?.length ? (
            <div className="text-center py-12 text-gray-400 text-sm">No cities yet.</div>
          ) : (
            <table className="w-full text-sm">
              <thead className="bg-gray-50 border-b border-gray-200">
                <tr>
                  <th className="px-4 py-3 text-left font-medium text-gray-600">Name</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-600">Hindi Name</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-600">PIN Prefix</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-600">Coordinates</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-600">Status</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {cities.map((city) => (
                  <tr
                    key={city.id}
                    onClick={() => setSelectedCityId(city.id)}
                    className={`cursor-pointer transition-colors hover:bg-gray-50 ${
                      selectedCityId === city.id ? 'bg-teal-50' : ''
                    }`}
                  >
                    <td className="px-4 py-3 font-medium text-gray-800">{city.name}</td>
                    <td className="px-4 py-3 text-gray-600">{city.nameHi}</td>
                    <td className="px-4 py-3 text-gray-600">{city.pinCodePrefix}</td>
                    <td className="px-4 py-3 text-gray-500 text-xs">
                      {city.lat.toFixed(4)}, {city.lng.toFixed(4)}
                    </td>
                    <td className="px-4 py-3">
                      <span
                        className={`px-2 py-1 rounded-full text-xs font-medium ${
                          city.isActive
                            ? 'bg-green-100 text-green-700'
                            : 'bg-gray-100 text-gray-500'
                        }`}
                      >
                        {city.isActive ? 'Active' : 'Inactive'}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </section>

      {/* Localities */}
      <section>
        <div className="flex items-center justify-between mb-3">
          <div>
            <h3 className="text-lg font-semibold text-gray-700">Localities</h3>
            {selectedCityId ? (
              <p className="text-xs text-gray-500 mt-0.5">
                Showing localities for{' '}
                <span className="font-medium text-[#0F5F5A]">
                  {cities?.find((c) => c.id === selectedCityId)?.name}
                </span>
              </p>
            ) : (
              <p className="text-xs text-gray-500 mt-0.5">Select a city above to view localities</p>
            )}
          </div>
          {selectedCityId && (
            <button
              onClick={() => setAddLocalityOpen(true)}
              className="flex items-center gap-2 px-3 py-2 bg-[#E8913A] text-white text-sm rounded-lg hover:bg-[#d47e28] font-medium"
            >
              <Plus size={16} />
              Add Locality
            </button>
          )}
        </div>

        <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
          {!selectedCityId ? (
            <div className="text-center py-12 text-gray-400 text-sm">
              Click a city row above to load its localities.
            </div>
          ) : localitiesLoading ? (
            <div className="flex items-center justify-center py-12">
              <Loader2 size={28} className="animate-spin text-[#0F5F5A]" />
            </div>
          ) : !localities?.length ? (
            <div className="text-center py-12 text-gray-400 text-sm">No localities yet.</div>
          ) : (
            <table className="w-full text-sm">
              <thead className="bg-gray-50 border-b border-gray-200">
                <tr>
                  <th className="px-4 py-3 text-left font-medium text-gray-600">Name</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-600">Hindi Name</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-600">Coordinates</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-600">Status</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {localities.map((loc) => (
                  <tr key={loc.id} className="hover:bg-gray-50 transition-colors">
                    <td className="px-4 py-3 font-medium text-gray-800">{loc.name}</td>
                    <td className="px-4 py-3 text-gray-600">{loc.nameHi}</td>
                    <td className="px-4 py-3 text-gray-500 text-xs">
                      {loc.lat.toFixed(4)}, {loc.lng.toFixed(4)}
                    </td>
                    <td className="px-4 py-3">
                      <span
                        className={`px-2 py-1 rounded-full text-xs font-medium ${
                          loc.isActive
                            ? 'bg-green-100 text-green-700'
                            : 'bg-gray-100 text-gray-500'
                        }`}
                      >
                        {loc.isActive ? 'Active' : 'Inactive'}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </section>

      {/* Modals */}
      <AddCityModal open={addCityOpen} onClose={() => setAddCityOpen(false)} />
      <AddLocalityModal
        open={addLocalityOpen}
        cityId={selectedCityId}
        onClose={() => setAddLocalityOpen(false)}
      />
    </div>
  );
}
