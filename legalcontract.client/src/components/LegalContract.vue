<template>
  <div class="contracts-component">
    <h1>Legal Contracts</h1>
    <p>GET/POST/UPDATE/DELETE data from the server.</p>

    <!-- Form for Create/Update operations -->
    <div class="form-section">
      <h2>{{ editingContract ? 'Edit Contract' : 'Add New Contract' }}</h2>
      <form @submit.prevent="handleSubmit" class="contract-form">
        <div class="form-group">
          <label for="authorName">Author Name:</label>
          <input
            type="text"
            id="authorName"
            v-model="formData.authorName"
            required
            placeholder="Enter author name"
          />
        </div>

        <div class="form-group">
          <label for="legalEntityName">Legal Entity Name:</label>
          <input
            type="text"
            id="legalEntityName"
            v-model="formData.legalEntityName"
            required
            placeholder="Enter legal entity name"
          />
        </div>

        <div class="form-group">
          <label for="description">Description:</label>
          <textarea
            id="description"
            v-model="formData.description"
            required
            placeholder="Enter contract description"
            rows="3"
          ></textarea>
        </div>

        <div class="form-buttons">
          <button type="submit" class="btn btn-primary">
            {{ editingContract ? 'Update' : 'Create' }}
          </button>
          <button 
            type="button" 
            class="btn btn-secondary" 
            @click="cancelEdit"
            v-if="editingContract"
          >
            Cancel
          </button>
        </div>
      </form>
    </div>

    <!-- Loading state -->
    <div v-if="loading" class="loading">
      Loading...
    </div>

    <!-- Error message -->
    <div v-if="error" class="error">
      {{ error }}
    </div>

    <!-- Data table with CRUD operations -->
    <div v-if="contracts && contracts.length > 0" class="content">
      <table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Author Name</th>
            <th>Legal Entity</th>
            <th>Description</th>
            <th>Created At</th>
            <th>Updated At</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="contract in contracts" :key="contract.id">
            <td>{{ contract.id }}</td>
            <td>{{ contract.authorName }}</td>
            <td>{{ contract.legalEntityName }}</td>
            <td>{{ contract.description }}</td>
            <td>{{ formatDate(contract.createdAt) }}</td>
            <td>{{ formatDate(contract.updatedAt) }}</td>
            <td class="action-buttons">
              <button 
                @click="editContract(contract)" 
                class="btn btn-edit"
                title="Edit"
              >
                ✏️
              </button>
              <button 
                @click="deleteContract(contract.id)" 
                class="btn btn-delete"
                title="Delete"
              >
                🗑️
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div v-else-if="!loading" class="no-data">
      No contracts available.
    </div>
  </div>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';

  interface LegalContract {
    id: string;
    authorName: string;
    legalEntityName: string;
    description: string;
    createdAt: string;
    updatedAt: string | null;
  }

  interface FormData {
    authorName: string;
    legalEntityName: string;
    description: string;
  }

  interface Data {
    loading: boolean;
    error: string | null;
    contracts: LegalContract[];
    formData: FormData;
    editingContract: LegalContract | null;
  }

  export default defineComponent({
    data(): Data {
      return {
        loading: false,
        error: null,
        contracts: [],
        formData: {
          authorName: '',
          legalEntityName: '',
          description: ''
        },
        editingContract: null
      };
    },
    async created() {
      await this.fetchData();
    },
    watch: {
      '$route': 'fetchData'
    },
    methods: {
      async fetchData() {
        this.loading = true;
        this.error = null;

        try {
          const response = await fetch('api/legalcontract');
          if (response.ok) {
            this.contracts = await response.json();
          } else {
            throw new Error('Unable to load contracts. The API service might be offline. Start the API and refresh this page once it’s running');
          }
        } catch (err) {
          this.error = err instanceof Error ? err.message : 'An error occurred';
        } finally {
          this.loading = false;
        }
      },

      async handleSubmit() {
        if (this.editingContract) {
          await this.updateContract();
        } else {
          await this.createContract();
        }
      },

      async createContract() {
        this.loading = true;
        this.error = null;

        try {
          const response = await fetch('api/legalcontract', {
            method: 'POST',
            headers: {
              'Content-Type': 'application/json',
            },
            body: JSON.stringify(this.formData)
          });

          if (response.ok) {
            const newContract = await response.json();
            this.contracts.push(newContract);
            this.resetForm();
          } else {
            throw new Error('Failed to create contract');
          }
        } catch (err) {
          this.error = err instanceof Error ? err.message : 'Failed to create contract';
        } finally {
          this.loading = false;
        }
      },

      async updateContract() {
        if (!this.editingContract) return;

        this.loading = true;
        this.error = null;

        try {
          const response = await fetch(`api/legalcontract/${this.editingContract.id}`, {
            method: 'PUT',
            headers: {
              'Content-Type': 'application/json',
            },
            body: JSON.stringify(this.formData)
          });

          if (response.ok) {
            const updatedContract = await response.json();
            const index = this.contracts.findIndex(c => c.id === updatedContract.id);
            if (index !== -1) {
              this.contracts[index] = updatedContract;
            }
            this.cancelEdit();
          } else {
            throw new Error('Failed to update contract');
          }
        } catch (err) {
          this.error = err instanceof Error ? err.message : 'Failed to update contract';
        } finally {
          this.loading = false;
        }
      },

      async deleteContract(id: string) {
        if (!confirm('Are you sure you want to delete this contract?')) {
          return;
        }

        this.loading = true;
        this.error = null;

        try {
          const response = await fetch(`/api/legalcontract/${id}`, {
            method: 'DELETE'
          });

          if (response.ok) {
            this.contracts = this.contracts.filter(c => c.id !== id);
          } else if (response.status === 404) {
            throw new Error('Contract not found');
          } else {
            throw new Error('Failed to delete contract');
          }
        } catch (err) {
          this.error = err instanceof Error ? err.message : 'Failed to delete contract';
        } finally {
          this.loading = false;
        }
      },

      editContract(contract: LegalContract) {
        this.editingContract = contract;
        this.formData = {
          authorName: contract.authorName,
          legalEntityName: contract.legalEntityName,
          description: contract.description
        };
      },

      cancelEdit() {
        this.editingContract = null;
        this.resetForm();
      },

      resetForm() {
        this.formData = {
          authorName: '',
          legalEntityName: '',
          description: ''
        };
      },

      formatDate(dateString: string | null) {
        if (!dateString) return '-';
        return new Date(dateString).toLocaleString();
      }
    },
  });
</script>

<style scoped>
  th {
    font-weight: bold;
  }

  th, td {
    padding: 0.5rem;
    text-align: left;
  }

  .contracts-component {
    text-align: center;
    max-width: 1200px;
    margin: 0 auto;
    padding: 2rem;
  }

  table {
    margin: 2rem auto;
    border-collapse: collapse;
    width: 100%;
  }

  table, th, td {
    border: 1px solid #ddd;
  }

  thead {
    background-color: #f5f5f5;
  }

  .form-section {
    background: #f9f9f9;
    padding: 1.5rem;
    border-radius: 8px;
    margin-bottom: 2rem;
    text-align: left;
  }

  .contract-form {
    display: grid;
    gap: 1rem;
    max-width: 500px;
    margin: 0 auto;
  }

  .form-group {
    display: flex;
    flex-direction: column;
  }

  .form-group label {
    margin-bottom: 0.5rem;
    font-weight: bold;
  }

  .form-group input,
  .form-group textarea,
  .form-group select {
    padding: 0.5rem;
    border: 1px solid #ddd;
    border-radius: 4px;
    font-size: 1rem;
  }

  .form-group textarea {
    resize: vertical;
    min-height: 80px;
  }

  .form-buttons {
    display: flex;
    gap: 1rem;
    justify-content: center;
    margin-top: 1rem;
  }

  .btn {
    padding: 0.5rem 1rem;
    border: none;
    border-radius: 4px;
    cursor: pointer;
    font-size: 1rem;
    transition: background-color 0.3s;
  }

  .btn-primary {
    background-color: #007bff;
    color: white;
  }

  .btn-primary:hover {
    background-color: #0056b3;
  }

  .btn-secondary {
    background-color: #6c757d;
    color: white;
  }

  .btn-secondary:hover {
    background-color: #545b62;
  }

  .btn-edit {
    background-color: #ffc107;
    color: black;
    margin-right: 0.5rem;
  }

  .btn-edit:hover {
    background-color: #e0a800;
  }

  .btn-delete {
    background-color: #dc3545;
    color: white;
  }

  .btn-delete:hover {
    background-color: #c82333;
  }

  .action-buttons {
    display: flex;
    gap: 0.5rem;
    justify-content: center;
  }

  .loading, .error, .no-data {
    padding: 2rem;
    font-size: 1.2rem;
  }

  .error {
    color: #dc3545;
    background-color: #f8d7da;
    border: 1px solid #f5c6cb;
    border-radius: 4px;
    padding: 1rem;
  }

  .no-data {
    color: #6c757d;
    font-style: italic;
  }
</style>