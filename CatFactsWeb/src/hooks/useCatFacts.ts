import { useState, useCallback } from 'react';
import { useToast } from '@chakra-ui/react';
import { CatFact, GifSearchResult, ApiResponse } from '../types';
import { API_BASE_URL, API_ENDPOINTS } from '../constants';

export const useCatFacts = () => {
  const [vl_oHechoActual, setVl_oHechoActual] = useState<CatFact | null>(null);
  const [vl_sUrlGifActual, setVl_sUrlGifActual] = useState<string>('');
  const [vl_bCargandoHecho, setCargandoHecho] = useState(false);
  const [vl_bCargandoGif, setCargandoGif] = useState(false);
  
  const toast = useToast();

  const obtenerHechoAleatorio = useCallback(async () => {
    try {
      setCargandoHecho(true);
      const vl_oRespuesta = await fetch(`${API_BASE_URL}${API_ENDPOINTS.FACT}`);
      const vl_oResultado: ApiResponse<CatFact> = await vl_oRespuesta.json();
      
      if (vl_oResultado.success && vl_oResultado.data) {
        setVl_oHechoActual(vl_oResultado.data);
        await buscarGifParaHecho(vl_oResultado.data.fact);
      } else {
        throw new Error(vl_oResultado.message || 'Error al obtener el hecho');
      }
    } catch (vl_oError) {
      console.error('Error fetching fact:', vl_oError);
      toast({
        title: 'Error',
        description: 'No se pudo obtener el hecho sobre gatos',
        status: 'error',
        duration: 5000,
        isClosable: true,
      });
    } finally {
      setCargandoHecho(false);
    }
  }, [toast]);

  const buscarGifParaHecho = useCallback(async (vl_sTextoHecho: string) => {
    try {
      setCargandoGif(true);
      const vl_oRespuesta = await fetch(`${API_BASE_URL}${API_ENDPOINTS.GIF}?query=${encodeURIComponent(vl_sTextoHecho)}`);
      const vl_oResultado: ApiResponse<GifSearchResult> = await vl_oRespuesta.json();
      
      if (vl_oResultado.success && vl_oResultado.data?.gifUrl) {
        setVl_sUrlGifActual(vl_oResultado.data.gifUrl);
      } else {
        setVl_sUrlGifActual('');
        toast({
          title: 'Advertencia',
          description: 'No se pudo encontrar un GIF relacionado',
          status: 'warning',
          duration: 3000,
          isClosable: true,
        });
      }
    } catch (vl_oError) {
      console.error('Error searching GIF:', vl_oError);
      setVl_sUrlGifActual('');
      toast({
        title: 'Error',
        description: 'Error al buscar el GIF',
        status: 'error',
        duration: 5000,
        isClosable: true,
      });
    } finally {
      setCargandoGif(false);
    }
  }, [toast]);

  const refrescarGif = useCallback(async () => {
    if (vl_oHechoActual) {
      await buscarGifParaHecho(vl_oHechoActual.fact);
    }
  }, [vl_oHechoActual, buscarGifParaHecho]);

  return {
    vl_oHechoActual,
    vl_sUrlGifActual,
    vl_bCargandoHecho,
    vl_bCargandoGif,
    obtenerHechoAleatorio,
    buscarGifParaHecho,
    refrescarGif,
  };
};
