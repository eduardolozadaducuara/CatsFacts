import React, { useState, useEffect } from 'react';
import {
  ChakraProvider,
  Box,
  VStack,
  HStack,
  Text,
  Button,
  Image,
  Table,
  Thead,
  Tbody,
  Tr,
  Th,
  Td,
  Tabs,
  TabList,
  TabPanels,
  Tab,
  TabPanel,
  Container,
  Heading,
  Spinner,
} from '@chakra-ui/react';
import { MdRefresh, MdHistory, MdPets } from 'react-icons/md';
import { theme } from './theme';
import { useCatFacts } from './hooks/useCatFacts';
import { useHistory } from './hooks/useHistory';

const App: React.FC = () => {
  const [vl_iPestañaActiva, setPestañaActiva] = useState(0);
  
  const {
    vl_oHechoActual,
    vl_sUrlGifActual,
    vl_bCargandoHecho,
    vl_bCargandoGif,
    obtenerHechoAleatorio,
    refrescarGif,
  } = useCatFacts();

  const {
    vl_oHistorialBusquedas,
    vl_bCargandoHistorial,
    obtenerHistorial,
    formatearFecha,
  } = useHistory();

  useEffect(() => {
    obtenerHechoAleatorio();
    obtenerHistorial();
  }, [obtenerHechoAleatorio, obtenerHistorial]);

  useEffect(() => {
    if (vl_iPestañaActiva === 1) {
      obtenerHistorial();
    }
  }, [vl_iPestañaActiva, obtenerHistorial]);

  const renderizarPestañaResultadoActual = () => (
    <TabPanel>
      <VStack spacing={6} align="stretch">
        <Box textAlign="center">
          <Button
            colorScheme="teal"
            size="lg"
            onClick={obtenerHechoAleatorio}
            isLoading={vl_bCargandoHecho}
            loadingText="Obteniendo hecho..."
          >
            Obtener Nuevo Hecho
          </Button>
        </Box>

        {vl_oHechoActual && (
          <Box
            borderWidth="1px"
            borderRadius="lg"
            p={6}
            bg="white"
            _dark={{ bg: 'gray.800' }}
          >
            <HStack spacing={8} align="center" justify="center" minH="400px">
              <VStack spacing={4} flex="1" align="center">
                <Text fontWeight="bold" color="teal.500">
                  GIF Relacionado
                </Text>
                {vl_bCargandoGif ? (
                  <Spinner size="xl" color="teal.500" />
                ) : vl_sUrlGifActual ? (
                  <Image
                    src={vl_sUrlGifActual}
                    alt="GIF relacionado al hecho"
                    borderRadius="md"
                    maxH="300px"
                    objectFit="contain"
                  />
                ) : (
                  <Text color="gray.500">No hay GIF disponible</Text>
                )}
                <Button
                  leftIcon={<MdRefresh />}
                  colorScheme="blue"
                  variant="outline"
                  onClick={refrescarGif}
                  isLoading={vl_bCargandoGif}
                  size="sm"
                >
                  Refrescar GIF
                </Button>
              </VStack>

              <VStack spacing={4} flex="1" align="center">
                <Text fontWeight="bold" color="teal.500">
                  Hecho sobre Gatos
                </Text>
                <Text
                  fontSize="lg"
                  textAlign="center"
                  lineHeight="1.6"
                  color="gray.700"
                  _dark={{ color: 'gray.200' }}
                >
                  {vl_oHechoActual.fact}
                </Text>
                <Text color="gray.500" fontSize="sm">
                  Longitud: {vl_oHechoActual.length} caracteres
                </Text>
              </VStack>
            </HStack>
          </Box>
        )}
      </VStack>
    </TabPanel>
  );

  const renderizarPestañaHistorial = () => (
    <TabPanel>
      <VStack spacing={6} align="stretch">
        <Box textAlign="center">
          <Button
            colorScheme="teal"
            variant="outline"
            onClick={obtenerHistorial}
            isLoading={vl_bCargandoHistorial}
            leftIcon={<MdRefresh />}
          >
            Actualizar Historial
          </Button>
        </Box>

        {vl_bCargandoHistorial ? (
          <Box textAlign="center" py={8}>
            <Spinner size="xl" color="teal.500" />
            <Text mt={4}>Cargando historial...</Text>
          </Box>
        ) : vl_oHistorialBusquedas.length > 0 ? (
          <Box
            borderWidth="1px"
            borderRadius="lg"
            overflow="hidden"
            bg="white"
            _dark={{ bg: 'gray.800' }}
          >
            <Table variant="simple">
              <Thead bg="teal.500">
                <Tr>
                  <Th color="white">Fecha de Búsqueda</Th>
                  <Th color="white">Texto Completo del Dato</Th>
                  <Th color="white">Tres Palabras Usadas</Th>
                  <Th color="white">URL del GIF</Th>
                </Tr>
              </Thead>
              <Tbody>
                {vl_oHistorialBusquedas.map((vl_oHistorial) => (
                  <Tr key={vl_oHistorial.id}>
                    <Td>{formatearFecha(vl_oHistorial.searchDate)}</Td>
                    <Td maxW="300px">
                      <Text noOfLines={3}>{vl_oHistorial.completeFact}</Text>
                    </Td>
                    <Td>
                      <Text fontWeight="bold" color="teal.500">
                        {vl_oHistorial.searchQuery}
                      </Text>
                    </Td>
                    <Td maxW="200px">
                      <Text
                        fontSize="sm"
                        color="blue.500"
                        isTruncated
                        cursor="pointer"
                        onClick={() => window.open(vl_oHistorial.gifUrl, '_blank')}
                      >
                        {vl_oHistorial.gifUrl}
                      </Text>
                    </Td>
                  </Tr>
                ))}
              </Tbody>
            </Table>
          </Box>
        ) : (
          <Box textAlign="center" py={8}>
            <Text color="gray.500">No hay historial de búsquedas disponible</Text>
          </Box>
        )}
      </VStack>
    </TabPanel>
  );

  return (
    <ChakraProvider theme={theme}>
      <Container maxW="container.xl" py={8}>
        <VStack spacing={8} align="stretch">
          <Box textAlign="center">
            <Heading as="h1" size="xl" color="teal.500" mb={2}>
              <MdPets style={{ display: 'inline', marginRight: '8px' }} />
              Cat Facts & GIFs
            </Heading>
            <Text color="gray.600">Descubre hechos interesantes sobre gatos con GIFs divertidos</Text>
          </Box>

          <Tabs index={vl_iPestañaActiva} onChange={setPestañaActiva} variant="enclosed" colorScheme="teal">
            <TabList>
              <Tab>
                <MdPets style={{ marginRight: '8px' }} />
                Resultado Actual
              </Tab>
              <Tab>
                <MdHistory style={{ marginRight: '8px' }} />
                Historial de Búsquedas
              </Tab>
            </TabList>

            <TabPanels>
              {renderizarPestañaResultadoActual()}
              {renderizarPestañaHistorial()}
            </TabPanels>
          </Tabs>
        </VStack>
      </Container>
    </ChakraProvider>
  );
};

export default App; 