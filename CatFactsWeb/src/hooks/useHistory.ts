import { useState, useCallback } from 'react';
import { useToast } from '@chakra-ui/react';
import { SearchHistory, ApiResponse } from '../types';
import { API_BASE_URL, API_ENDPOINTS } from '../constants';

export const useHistory = () => {
  const [vl_oHistorialBusquedas, setVl_oHistorialBusquedas] = useState<SearchHistory[]>([]);
  const [vl_bCargandoHistorial, setCargandoHistorial] = useState(false);
  
  const toast = useToast();

  const obtenerHistorial = useCallback(async () => {
    try {
      setCargandoHistorial(true);
      const vl_oRespuesta = await fetch(`${API_BASE_URL}${API_ENDPOINTS.HISTORY}`);
      const vl_oResultado: ApiResponse<SearchHistory[]> = await vl_oRespuesta.json();
      
      if (vl_oResultado.success && vl_oResultado.data) {
        setVl_oHistorialBusquedas(vl_oResultado.data);
      } else {
        throw new Error(vl_oResultado.message || 'Error al obtener el historial');
      }
    } catch (vl_oError) {
      console.error('Error fetching history:', vl_oError);
      toast({
        title: 'Error',
        description: 'No se pudo cargar el historial',
        status: 'error',
        duration: 5000,
        isClosable: true,
      });
    } finally {
      setCargandoHistorial(false);
    }
  }, [toast]);

  const formatearFecha = useCallback((vl_sFecha: string): string => {
    return new Date(vl_sFecha).toLocaleString('es-ES', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }, []);

  return {
    vl_oHistorialBusquedas,
    vl_bCargandoHistorial,
    obtenerHistorial,
    formatearFecha,
  };
};
